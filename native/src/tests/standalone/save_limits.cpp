#include "../../modules/saves/record_reader.h"
#include "../../modules/saves/save_data_routes.h"
#include <algorithm>
#include <iostream>
#include <stdexcept>

namespace {

using f4forge::Channel;
using f4forge::DataValue;
namespace saves = f4forge::saves;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

struct TestRecord {
    std::uint32_t type;
    std::uint32_t version;
    std::uint32_t length;
    saves::Bytes payload;
};

struct TestReader {
    std::vector<TestRecord> records;
    mutable std::size_t next = 0;
    mutable std::size_t reads = 0;

    bool GetNextRecordInfo(std::uint32_t& type, std::uint32_t& version, std::uint32_t& length) const
    {
        if (next == records.size()) {
            return false;
        }
        const auto& record = records[next++];
        type = record.type;
        version = record.version;
        length = record.length;
        return true;
    }

    std::uint32_t ReadRecordData(std::uint8_t* buffer, std::uint32_t capacity) const
    {
        ++reads;
        const auto& bytes = records[next - 1].payload;
        Require(bytes.size() <= capacity, "Test buffer too small.");
        std::ranges::copy(bytes, buffer);
        return static_cast<std::uint32_t>(bytes.size());
    }
};

void CheckHeaders()
{
    saves::SaveDataStore source;
    const std::string id(saves::MaxPluginIdBytes, 'p');
    const std::string key(saves::MaxKeyBytes, 'k');
    source.Set(id, key, saves::Bytes(saves::MaxValueBytes, 42));
    const auto entry = source.Records().front();
    const auto size = static_cast<std::uint32_t>(entry.payload.size());
    const auto type = entry.type;
    const auto version = entry.version;
    const TestReader reader{{
        {type, version, size + 1, {}},
        {type, version, 9, {}},
        {type + 1, version, size, {}},
        {type, version + 1, size, {}},
        {type, version, 10, {0}},
        {type, version, size, entry.payload}
    }};
    saves::SaveDataStore loaded;
    int warnings = 0;
    saves::ReadRecords(reader, loaded, [&](std::string_view) {
        ++warnings;
    });
    Require(reader.reads == 2, "Invalid headers reached the payload reader.");
    Require(warnings == 5, "Missing record warning.");
    Require(loaded.Get(id, key) == source.Get(id, key), "A valid record after a corrupt one was lost.");
}

void CheckChunks()
{
    Channel channel;
    saves::SaveDataStore store;
    saves::SaveDataRoutes routes(channel, store, [](std::uint32_t id) { return id; });
    const auto& serializer = channel.Serializer();
    const auto call = [&](const char* method, const DataValue& arguments) {
        const auto request = serializer.Serialize({{"method", method}, {"arguments", arguments}});
        return serializer.Deserialize(channel.Call(request));
    };
    for (int index = 0; index < 4096; ++index) {
        auto key = std::to_string(index);
        key.resize(saves::MaxKeyBytes, '\x01');
        store.Set("Alpha", key, {1});
    }
    store.Set("Beta", "Ω", {});
    store.Set("Gamma", "other", {});
    DataValue arguments = {{"pluginId", "Alpha"}, {"limit", 256}};
    std::vector<std::string> keys;
    for (int index = 0; index < 16; ++index) {
        const auto result = call("saves.list_keys", arguments);
        const auto chunk = result.at("value").get<std::vector<std::string>>();
        Require(chunk.size() == 256, "A full chunk was truncated.");
        keys.insert(keys.end(), chunk.begin(), chunk.end());
        arguments["after"] = chunk.back();
    }
    Require(call("saves.list_keys", arguments).at("value").empty(), "Missing final empty chunk.");
    Require(keys == store.Keys("Alpha"), "Key order, contents or isolation changed.");
    const auto ids = call("saves.list_plugins", {{"limit", 2}, {"after", "Alpha"}});
    Require(ids.at("value") == DataValue({"Beta", "Gamma"}), "Repeated or missing plugin ID.");
    for (const int invalid : {-1, 0, 257}) {
        arguments["limit"] = invalid;
        Require(call("saves.list_keys", arguments).at("success") == false, "Invalid chunk size accepted.");
    }
}

}

int main()
{
    try {
        CheckHeaders();
        CheckChunks();
        std::cout << "Co-save record bounds and chunked lists passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
