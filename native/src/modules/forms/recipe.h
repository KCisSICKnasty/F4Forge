#pragma once

#include "form_creation.h"
#include <set>
#include <vector>

namespace f4forge::forms {

struct RecipeInput {
    std::uint32_t id;
    std::uint32_t count;
};

struct RecipeFields {
    std::optional<std::uint32_t> output;
    std::optional<std::uint32_t> bench;
    std::optional<std::uint16_t> count;
    std::optional<std::uint16_t> priority;
    std::optional<std::vector<RecipeInput>> ingredients;

    explicit RecipeFields(const DataValue& fields)
    {
        if (HasFormField(fields, "createdItemId")) {
            output = RequiredFormId(fields, "createdItemId");
        }
        if (HasFormField(fields, "benchKeywordId")) {
            bench = RequiredFormId(fields, "benchKeywordId");
        }
        if (HasFormField(fields, "count")) {
            count = static_cast<std::uint16_t>(ReadUnsigned(fields.at("count"), "count", UINT16_MAX));
            if (*count == 0) {
                throw std::invalid_argument("A recipe must produce at least one item.");
            }
        }
        if (HasFormField(fields, "workshopPriority")) {
            priority = static_cast<std::uint16_t>(ReadUnsigned(fields.at("workshopPriority"), "workshopPriority", UINT16_MAX));
        }
        if (!HasFormField(fields, "requiredItems")) {
            return;
        }
        const auto& items = fields.at("requiredItems");
        if (!items.is_array() || items.size() > 256) {
            throw std::invalid_argument("A recipe accepts up to 256 ingredients.");
        }
        ingredients.emplace();
        std::set<std::uint32_t> seen;
        for (const auto& item : items) {
            const auto id = RequiredFormId(item, "formId");
            const auto amount = ReadUnsigned(item.at("count"), "count", INT32_MAX);
            if (amount == 0 || !seen.insert(id).second) {
                throw std::invalid_argument("Ingredients must be unique with positive counts.");
            }
            ingredients->push_back({id, static_cast<std::uint32_t>(amount)});
        }
    }

    bool HasReferences() const
    {
        return output || bench || (ingredients && !ingredients->empty());
    }
};

}
