#include "fixture.h"
#include "../../modules/forms/form_creation.h"
#include "../../modules/forms/types/recipe_archive.h"

namespace {

using fixture::DataValue;
using fixture::Require;
using namespace f4forge::forms;

template<class Operation>
void Reject(Operation operation)
{
    try {
        operation();
    } catch (const std::invalid_argument&) {
        return;
    }
    throw std::runtime_error("Expected invalid form arguments.");
}

void CheckArchive()
{
    constexpr auto output = 0xFF000010u;
    constexpr auto recipe = 0xFF000001u;
    const DataValue fields{{"createdItemId", output}, {"benchKeywordId", 0x1234},
        {"requiredItems", DataValue::array({{{"formId", 12}, {"count", 3}}})}};
    const RecipeFields valid(fields);
    Require(valid.output == output && valid.ingredients->front().count == 3, "Recipe inputs changed.");
    Reject([] { RecipeFields invalid(DataValue{{"count", 0}}); });
    Reject([] { RecipeFields invalid(DataValue{{"count", 65536}}); });
    auto duplicate = fields;
    duplicate["requiredItems"].push_back(fields.at("requiredItems").front());
    Reject([&] { RecipeFields invalid(duplicate); });

    DataValue args{{"pluginId", "Test"}, {"id", "Output"}, {"savedFormId", output},
        {"fields", DataValue::object()}, {"lifetime", "Persistent"}};
    ArchivedForm item{"MISC", args, {{0x14, 4}}};
    const auto decoded = ArchivedForm::Decode(item.Encode());
    Require(decoded.inventory.at(0x14) == 4 && decoded.Id() == output, "Inventory round trip failed.");
    auto damaged = item.Encode();
    damaged["inventory"][0]["count"] = -1;
    Reject([&] { ArchivedForm::Decode(damaged); });
    args["savedFormId"] = recipe;
    args["id"] = "Recipe";
    args["fields"] = fields;
    FormRecords records{{recipe, ArchivedForm{"COBJ", args, {}, nullptr, {.visitFields = VisitRecipeFields}}}, {output, decoded}};
    std::vector<std::uint32_t> restored;
    std::vector<std::uint32_t> failed;
    const auto collect = [&](const ArchivedForm& record) { restored.push_back(record.Id()); };
    const auto report = [&](std::uint32_t id, const char*) { failed.push_back(id); };
    RestoreInOrder(records, collect, report);
    Require(restored == std::vector{output, recipe} && failed.empty(), "Dependency order was lost.");
    restored.clear();
    records.at(output).declaration["sourceId"] = recipe;
    RestoreInOrder(records, collect, report);
    Require(restored.empty() && failed.size() == 2, "A dependency cycle was accepted.");
    records.erase(output);
    failed.clear();
    RestoreInOrder(records, collect, report);
    Require(restored.empty() && failed == std::vector{recipe}, "A missing dependency was ignored.");
    Require(MissingItems(5, 3) == 2 && MissingItems(5, 5) == 0 && MissingItems(5, 6) == 0,
        "Restoration must add only missing copies.");
}

void CheckForms(fixture::Fixture&)
{
    CheckArchive();
    const DataValue fields{{"name", "Chip Ω"}, {"weight", 0}, {"value", 0}, {"model", nullptr}};
    const MiscItemFields item(fields);
    Require(item.name == "Chip Ω" && item.weight == 0 && item.value == 0 && !item.model,
        "Explicit zero overrides and missing fields must remain distinct.");
    Reject([] { MiscItemFields invalid(DataValue{{"weight", -1}}); });
    Reject([] { MiscItemFields invalid(DataValue{{"value", 0.5}}); });
    Reject([] { MiscItemFields invalid(DataValue{{"value", 2147483648u}}); });
    Reject([] { MiscItemFields invalid(DataValue{{"name", std::string("A\0B", 3)}}); });

    DataValue args{{"pluginId", "Example"}, {"id", "Chip"}, {"fields", fields}, {"lifetime", "Persistent"}};
    const FormDeclaration declaration(args);
    args["savedFormId"] = 0x1234;
    Reject([&] { FormDeclaration invalid(args); });
    args["savedFormId"] = nullptr;
    args["sourceId"] = 1;
    Reject([&] { FormDeclaration invalid(args); });

    const auto occupied = [](std::uint32_t id) { return id == 0xFF000001 || id == 0xFFFFFFFE; };
    Require(AvailableFormId(0, 0xFFFFFFFE, occupied) == 0xFF000002, "ID rollover reused a reserved ID.");
    Require(AvailableFormId(0xFF000003, 0, occupied) == 0xFF000003, "Saved identity changed.");
    bool collision = false;
    try {
        AvailableFormId(0xFF000001, 0, occupied);
    } catch (const std::runtime_error&) {
        collision = true;
    }
    Require(collision, "A saved ID must never replace an existing form.");

    FormCreationRegistry registry;
    Reject([&] {
        registry.GetOrCreate(1, declaration, "MISC", fields, []() -> std::uint32_t {
            throw std::invalid_argument("Registration failed.");
        });
    });
    std::uint32_t next = 0xFF000001;
    const auto allocate = [&] { return next++; };
    const auto id = registry.GetOrCreate(1, declaration, "MISC", fields, allocate);
    auto repeated = declaration;
    repeated.saved = id;
    Require(registry.GetOrCreate(1, repeated, "MISC", fields, allocate) == id, "Repeated registration.");
    Reject([&] { registry.GetOrCreate(1, declaration, "GLOB", fields, allocate); });
    Reject([&] { registry.GetOrCreate(1, declaration, "MISC", DataValue::object(), allocate); });
    auto other = declaration;
    other.plugin = "Second";
    Require(registry.GetOrCreate(1, other, "MISC", fields, allocate) == id + 1, "Plugin scope was lost.");
    Require(registry.GetOrCreate(2, declaration, "MISC", fields, allocate) == id + 2, "Stale session reused.");
}

}

int main()
{
    return fixture::Run(CheckForms);
}
