#pragma once

#include "recipe.h"
#include "related_form.h"
#include <RE/B/BGSConstructibleObject.h>

namespace f4forge::forms {

inline RE::TESForm* RecipeReference(std::uint32_t id)
{
    auto* form = RE::TESForm::GetFormByID(id);
    if (form == nullptr || form->IsDeleted()) {
        throw std::invalid_argument("A recipe reference is missing or deleted.");
    }
    return form;
}

inline void Apply(RE::BGSConstructibleObject& recipe, RE::BGSConstructibleObject* source, const DataValue& fields)
{
    const RecipeFields changes(fields);
    if (source == nullptr && (!changes.output || !changes.bench)) {
        throw std::invalid_argument("New recipes require an output and a bench keyword.");
    }
    // Neither engine-owned condition chains nor typed keyword buffers may be shared.
    if (source != nullptr && (source->conditions || source->filterKeywords.size != 0)) {
        throw std::invalid_argument("Cloning a recipe with conditions or category filters is unsupported.");
    }
    auto* output = changes.output ? RecipeReference(*changes.output) : source->createdItem;
    if (output == nullptr || (output->As<RE::TESBoundObject>() == nullptr &&
        output->GetFormType() != RE::ENUM_FORM_ID::kOMOD)) {
        throw std::invalid_argument("The recipe output must be a bound object or an object modification.");
    }
    auto* bench = changes.bench ? RecipeReference(*changes.bench)->As<RE::BGSKeyword>() : source->benchKeyword;
    if (bench == nullptr) {
        throw std::invalid_argument("The workbench keyword must be a KYWD form.");
    }
    using Requirements = std::remove_pointer_t<decltype(recipe.requiredItems)>;
    auto requirements = std::make_unique<Requirements>();
    if (changes.ingredients) {
        for (const auto& entry : *changes.ingredients) {
            auto* item = RecipeReference(entry.id);
            if (item->As<RE::TESBoundObject>() == nullptr && item->GetFormType() != RE::ENUM_FORM_ID::kCMPO) {
                throw std::invalid_argument("An ingredient must be an inventory item or crafting component.");
            }
            requirements->emplace_back(item, RE::BGSTypedFormValuePair::SharedVal{entry.count});
        }
    } else if (source != nullptr && source->requiredItems != nullptr) {
        for (const auto& entry : *source->requiredItems) {
            requirements->emplace_back(entry.first, entry.second);
        }
    }

    recipe.createdItem = output;
    recipe.benchKeyword = bench;
    recipe.data.numConstructed = changes.count.value_or(source != nullptr ? source->data.numConstructed : 1);
    recipe.data.workshopPriority = changes.priority.value_or(source != nullptr ? source->data.workshopPriority : 0);
    if (recipe.requiredItems == nullptr) {
        recipe.requiredItems = requirements.release();
    } else {
        *recipe.requiredItems = std::move(*requirements);
    }
}

inline DataValue ReadRecipe(RE::TESForm& form, const DataValue&)
{
    auto& recipe = RequireType<RE::BGSConstructibleObject>(form);
    auto inputs = DataValue::array();
    if (recipe.requiredItems != nullptr) {
        for (const auto& entry : *recipe.requiredItems) {
            if (entry.first == nullptr) {
                throw std::runtime_error("The recipe contains an unresolved ingredient.");
            }
            inputs.push_back({{"formId", entry.first->GetFormID()}, {"count", entry.second.i}});
        }
    }
    return {{"createdItemId", recipe.createdItem ? recipe.createdItem->GetFormID() : 0},
        {"benchKeywordId", recipe.benchKeyword ? recipe.benchKeyword->GetFormID() : 0},
        {"count", recipe.data.numConstructed}, {"workshopPriority", recipe.data.workshopPriority},
        {"requiredItems", std::move(inputs)}};
}

}
