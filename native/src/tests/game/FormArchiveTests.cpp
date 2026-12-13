#include "fixture.h"
#include "../../modules/forms/archive_reader.h"
#include <array>
#include <cstring>

namespace {

using fixture::Require;

struct File {
    void* file = nullptr;
    void* lockedFile = nullptr;
    void* threadSafeParent = nullptr;
    char path[260]{};
    char filename[260]{};
    std::uint32_t actualChunkSize = 3;
    unsigned closes = 0;
    unsigned reads = 0;

    bool OpenTES(int mode, bool lock) { return mode == 0 && lock; }

    bool OpenTES(char* directory, const char* name, int mode, bool lock)
    {
        return std::string(directory) == "Data" && std::string(name) == "Sample.esm" && OpenTES(mode, lock);
    }

    bool CloseTES(bool force)
    {
        ++closes;
        return force;
    }

    bool NextGroup() { return true; }
    bool NextForm(bool skipIgnored) { return skipIgnored; }
    bool NextChunk() { return true; }
    std::uint32_t GetTESChunk() { return 42; }

    bool GetChunkData(char* output)
    {
        ++reads;
        std::memcpy(output, "a\0b", 3);
        return true;
    }

    bool GetChunkData(void* output, std::uint32_t size)
    {
        return size == 3 && GetChunkData(static_cast<char*>(output));
    }
};

using Reader = f4forge::forms::ArchiveReader<File, 0>;

void CheckArchive(fixture::Fixture&)
{
    File file;
    Reader::ReadPath(file, "Data", "Sample.esm", true, [](Reader& reader) {
        Require(reader.NextGroup() && reader.NextForm(true) && reader.NextChunk(), "Traversal failed.");
        Require(reader.ChunkId() == 42, "Wrong chunk ID.");
        Require(reader.ReadChunk(3) == std::vector<char>{'a', '\0', 'b'}, "Lost embedded zero.");
        std::array<std::byte, 3> bytes{};
        reader.ReadInto(bytes);
        Require(bytes[2] == std::byte{'b'}, "Bounded read failed.");
    });
    Require(file.closes == 1 && file.reads == 2, "File lifetime mismatch.");
    try {
        Reader::Read(file, true, [](Reader& reader) { reader.ReadChunk(2); });
        throw std::runtime_error("Oversized chunk accepted.");
    } catch (const std::length_error&) {
        Require(file.closes == 2 && file.reads == 2, "Failed read leaked a cursor or touched the buffer.");
    }
    file.file = &file;
    try {
        Reader::Read(file, true, [](Reader&) {});
        throw std::runtime_error("Shared cursor accepted.");
    } catch (const std::invalid_argument&) {
        Require(file.closes == 2, "Closed a borrowed cursor.");
    }
}

}

int main()
{
    return fixture::Run(CheckArchive);
}
