#pragma once

#include "engine_access.h"
#include <cstdint>
#include <functional>
#include <span>
#include <string>
#include <vector>

namespace f4forge::forms {

// The caller supplies a private, initialized file object, never a data handler cursor.
template<class File, auto ReadOnly>
class ArchiveReader final {
public:
    using Visit = std::function<void(ArchiveReader&)>;

    static void Read(File& file, bool lock, const Visit& visit)
    {
        RequireClosed(file);
        VisitOpenFile(file, file.OpenTES(ReadOnly, lock), visit);
    }

    static void ReadPath(File& file, std::string directory, const std::string& name, bool lock, const Visit& visit)
    {
        RequireClosed(file);
        if (directory.size() >= sizeof(file.path) || directory.find('\0') != std::string::npos
            || name.empty() || name.size() >= sizeof(file.filename) || name.find('\0') != std::string::npos
            || name.find_first_of("/\\:") != std::string::npos) {
            throw std::invalid_argument("Invalid TES directory or filename.");
        }
        VisitOpenFile(file, file.OpenTES(directory.data(), name.c_str(), ReadOnly, lock), visit);
    }

    ArchiveReader(const ArchiveReader&) = delete;
    ArchiveReader& operator=(const ArchiveReader&) = delete;

    bool NextGroup()
    {
        RequireEngineThread();
        return file_.NextGroup();
    }

    bool NextForm(bool skipIgnored)
    {
        RequireEngineThread();
        return file_.NextForm(skipIgnored);
    }

    bool NextChunk()
    {
        RequireEngineThread();
        return file_.NextChunk();
    }

    std::uint32_t ChunkId() const
    {
        RequireEngineThread();
        return file_.GetTESChunk();
    }

    // The zero-limit CommonLib overload reads the entire current chunk.
    // Allocate from its decoded size, including a spare terminator for text.
    std::vector<char> ReadChunk(std::uint32_t maximumBytes)
    {
        RequireEngineThread();
        const auto size = file_.actualChunkSize;
        if (size > maximumBytes) {
            throw std::length_error("The TES chunk exceeds the requested limit.");
        }
        std::vector<char> bytes(static_cast<std::size_t>(size) + 1);
        if (size != 0 && !file_.GetChunkData(bytes.data())) {
            throw std::runtime_error("Failed to read a TES chunk.");
        }
        bytes.resize(size);
        return bytes;
    }

    void ReadInto(std::span<std::byte> destination)
    {
        RequireEngineThread();
        const auto size = file_.actualChunkSize;
        if (size > destination.size()) {
            throw std::length_error("The destination cannot hold the TES chunk.");
        }
        if (size != 0 && !file_.GetChunkData(destination.data(), size)) {
            throw std::runtime_error("Failed to read a TES chunk.");
        }
    }

private:
    explicit ArchiveReader(File& file) : file_(file) {}

    static void RequireClosed(const File& file)
    {
        RequireEngineThread();
        if (file.file != nullptr || file.lockedFile != nullptr || file.threadSafeParent != nullptr) {
            throw std::invalid_argument("A closed private TES file is required.");
        }
    }

    static void VisitOpenFile(File& file, bool opened, const Visit& visit)
    {
        if (!opened) {
            throw std::runtime_error("Failed to open a TES file for reading.");
        }
        ArchiveReader reader(file);
        try {
            visit(reader);
        } catch (...) {
            static_cast<void>(file.CloseTES(true));
            throw;
        }
        if (!file.CloseTES(true)) {
            throw std::runtime_error("Failed to close the TES file.");
        }
    }

    File& file_;
};

}
