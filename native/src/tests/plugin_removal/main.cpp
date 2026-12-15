#include "../../modules/forms/saved_declarations.h"
#include <iostream>

namespace
{
using namespace f4forge;
using namespace f4forge::forms;
using saves::Bytes;
using saves::SaveDataStore;

constexpr auto itemId = 0xFF001234u;
constexpr auto playerId = 0x14u;
constexpr auto containerId = 0x1234u;
constexpr auto creator = "Removed.Plugin";
constexpr auto archiveOwner = "F4Forge.Forms";

void Require(bool condition, std::string_view message)
{
    if (!condition)
    {
        throw std::runtime_error(std::string(message));
    }
}

void Reload(const SaveDataStore& source, SaveDataStore& destination)
{
    for (const auto& record : source.Records())
    {
        const auto error = destination.Load(record.type, record.version, record.payload);
        if (error)
        {
            throw std::runtime_error(*error);
        }
    }
}

ArchivedForm Item()
{
    const DataValue fields{{"name", "Token Ω"}, {"value", 5}, {"weight", 0}};
    DataValue declaration{
        {"pluginId", creator},
        {"id", "Token"},
        {"lifetime", "Persistent"},
        {"savedFormId", itemId},
        {"fields", fields}
    };
    return {"MISC", std::move(declaration), {{playerId, 3}, {containerId, 2}}};
}

void CheckRemovalAndReinstall()
{
    const auto serializer = CreateDataSerializer();
    const auto key = "record." + std::to_string(itemId);
    const auto encoded = serializer->Serialize(Item().Encode());
    const Bytes identity{'M', 'I', 'S', 'C', 0x34, 0x12, 0x00, 0xFF};
    SaveDataStore original;
    original.Set(archiveOwner, key, Bytes(encoded.begin(), encoded.end()));
    original.Set(creator, "forms.v1.Token", identity);
    original.Set(creator, "progress", {1, 0, 255});

    // No managed assembly or plugin callbacks take part in this load and save.
    SaveDataStore withoutPlugin;
    Reload(original, withoutPlugin);
    const auto bytes = withoutPlugin.Get(archiveOwner, key);
    Require(bytes.has_value(), "The framework lost the item declaration.");
    const auto record = ArchivedForm::Decode(serializer->Deserialize(std::string(bytes->begin(), bytes->end())));
    Require(record.Id() == itemId && record.type == "MISC", "The archived identity changed.");
    Require(record.inventory.at(playerId) == 3 && record.inventory.at(containerId) == 2,
        "Inventory owners or counts changed without the plugin.");

    FormRecords records{{itemId, record}};
    FormCreationRegistry registry;
    unsigned allocations = 0;
    const auto allocate = [&] {
        ++allocations;
        return itemId;
    };
    const auto registerItem = [&](const ArchivedForm& item) {
        const FormDeclaration request(item.declaration);
        return registry.GetOrCreate(1, request, item.type, item.declaration.at("fields"), allocate);
    };
    std::uint32_t quantity = 1;
    RestoreInOrder(records, [&](const ArchivedForm& item) {
        Require(registerItem(item) == itemId, "Restoration changed the runtime identity.");
        quantity += MissingItems(item.inventory.at(playerId), quantity);
    }, [](std::uint32_t, std::string_view error) {
        throw std::runtime_error(std::string(error));
    });
    Require(quantity == 3 && MissingItems(3, quantity) == 0, "Restoration duplicated the item.");

    withoutPlugin.Set("Other.Plugin", "progress", {2});
    SaveDataStore reinstalled;
    Reload(withoutPlugin, reinstalled);
    Require(reinstalled.Get(archiveOwner, key) == bytes, "A later save discarded the declaration.");
    Require(reinstalled.Get(creator, "forms.v1.Token") == identity, "The plugin lost the original ID.");
    Require(reinstalled.Get(creator, "progress") == original.Get(creator, "progress"),
        "Unrelated plugin data changed during removal.");
    Require(registerItem(Item()) == itemId && allocations == 1, "Re-declaring the restored item allocated a duplicate.");
}
}

int main()
{
    try
    {
        CheckRemovalAndReinstall();
        std::cout << "Plugin removal and reinstallation checks passed.\n";
        return 0;
    }
    catch (const std::exception& error)
    {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
