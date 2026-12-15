#pragma once

#include "recipe.h"
#include "../saves/save_data_store.h"
#include <functional>
#include <queue>

namespace f4forge::forms {

using OwnerCounts = std::map<std::uint32_t, std::uint32_t>;

struct ArchivedForm {
    std::string type;
    DataValue declaration;
    OwnerCounts inventory;
    DataValue state = nullptr;

    std::uint32_t Id() const { return RequiredFormId(declaration, "savedFormId"); }

    DataValue Encode() const
    {
        auto counts = DataValue::array();
        for (const auto& [owner, count] : inventory) {
            counts.push_back({{"owner", owner}, {"count", count}});
        }
        return {{"version", 1}, {"type", type}, {"declaration", declaration},
            {"state", state}, {"inventory", std::move(counts)}};
    }

    static ArchivedForm Decode(const DataValue& data)
    {
        if (ReadUnsigned(data.at("version"), "version", UINT32_MAX) != 1 || !data.at("inventory").is_array()) {
            throw std::invalid_argument("Invalid form archive version or inventory.");
        }
        ArchivedForm result{ReadFormTextField(data, "type", 4), data.at("declaration"), {}};
        result.state = data.at("state");
        if (!result.state.is_null()) {
            if (result.type == "FLST" && result.state.is_array()) {
                for (const auto& value : result.state) {
                    ReadUnsigned(value, "entry", UINT32_MAX);
                }
            } else if (result.type != "GLOB" || !result.state.is_number() ||
                !std::isfinite(result.state.get<float>())) {
                throw std::invalid_argument("Invalid saved form state.");
            }
        }
        const FormDeclaration request(result.declaration);
        if (request.lifetime != "Persistent" || !IsCreatedFormId(request.saved)) {
            throw std::invalid_argument("Expected a registered persistent declaration.");
        }
        for (const auto& entry : data.at("inventory")) {
            const auto owner = RequiredFormId(entry, "owner");
            const auto count = static_cast<std::uint32_t>(ReadUnsigned(entry.at("count"), "count", INT32_MAX));
            if (count == 0 || !result.inventory.emplace(owner, count).second) {
                throw std::invalid_argument("Invalid inventory count or duplicate owner.");
            }
        }
        return result;
    }

    // Visit only form references. Numeric values such as weights and counts are never IDs.
    template<class Visit>
    void References(Visit visit)
    {
        if (HasFormField(declaration, "sourceId")) {
            visit(declaration.at("sourceId"));
        }
        if (type != "COBJ") {
            return;
        }
        auto& fields = declaration.at("fields");
        for (const auto* name : {"createdItemId", "benchKeywordId"}) {
            if (HasFormField(fields, name)) {
                visit(fields.at(name));
            }
        }
        if (HasFormField(fields, "requiredItems")) {
            for (auto& entry : fields.at("requiredItems")) {
                visit(entry.at("formId"));
            }
        }
    }
};

using FormRecords = std::map<std::uint32_t, ArchivedForm>;

// Saved IDs are not necessarily in creation order. Only release dependents after
// their source, recipe output and ingredients have been registered successfully.
template<class Restore, class Failure>
void RestoreInOrder(FormRecords& records, Restore restore, Failure failure)
{
    std::map<std::uint32_t, std::size_t> waiting;
    std::map<std::uint32_t, std::vector<std::uint32_t>> dependents;
    std::queue<std::uint32_t> ready;
    for (auto& [id, record] : records) {
        auto& count = waiting[id];
        record.References([&](const DataValue& value) {
            const auto dependency = static_cast<std::uint32_t>(ReadUnsigned(value, "dependency", UINT32_MAX));
            if (IsCreatedFormId(dependency)) {
                dependents[dependency].push_back(id);
                ++count;
            }
        });
        if (count == 0) {
            ready.push(id);
        }
    }
    while (!ready.empty()) {
        const auto id = ready.front();
        ready.pop();
        waiting.erase(id);
        try {
            restore(records.at(id));
        } catch (const std::exception& error) {
            failure(id, error.what());
            continue;
        }
        for (const auto dependent : dependents[id]) {
            if (--waiting.at(dependent) == 0) {
                ready.push(dependent);
            }
        }
    }
    for (const auto& entry : waiting) {
        failure(entry.first, "Missing, failed or circular form dependency.");
    }
}

inline std::uint32_t MissingItems(std::uint32_t expected, std::uint32_t actual)
{
    return expected > actual ? expected - actual : 0;
}

}
