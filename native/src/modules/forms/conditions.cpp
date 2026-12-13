#include "related_form.h"
#include <cmath>
#include <optional>

namespace f4forge::forms {
namespace {

RE::TESCondition& Conditions(RE::TESForm& owner)
{
    if (auto* recipe = owner.As<RE::BGSConstructibleObject>()) {
        return recipe->conditions;
    }
    if (auto* perk = owner.As<RE::BGSPerk>()) {
        return perk->perkConditions;
    }
    if (auto* effect = owner.As<RE::EffectSetting>()) {
        return effect->conditions;
    }
    throw std::invalid_argument("A recipe, perk or magic effect is required.");
}

std::vector<RE::TESConditionItem*> Items(const RE::TESCondition& conditions)
{
    std::vector<RE::TESConditionItem*> items;
    if (!conditions) {
        return items;
    }
    // Bound traversal before invoking the engine on a possibly malformed chain.
    for (auto* item = conditions.head; item != nullptr; item = item->next) {
        if (items.size() > UINT16_MAX) {
            throw std::runtime_error("The condition list exceeds the supported index range.");
        }
        items.push_back(item);
    }
    return items;
}

std::optional<std::uint16_t> OptionalIndex(const DataValue& arguments, const char* name)
{
    if (!arguments.contains(name) || arguments.at(name).is_null()) {
        return std::nullopt;
    }
    return static_cast<std::uint16_t>(ReadUnsigned(arguments.at(name), name, UINT16_MAX));
}

const FormComponent component("forms.conditions", [](RouteSet& routes) {
    routes.Add("forms.conditions", OnForm([](RE::TESForm& form, const DataValue&) {
        auto result = DataValue::array();
        for (auto* item : Items(Conditions(form))) {
            const auto value = item->GetComparisonValue();
            if (!std::isfinite(value)) {
                throw std::runtime_error("The comparison value is not finite.");
            }
            result.push_back(DataValue{{"function", std::to_underlying(*item->data.functionData.function)},
                {"comparisonValue", value},
                {"comparison", static_cast<unsigned>(item->data.condition)},
                {"orWithNext", item->data.compareOr != 0}});
        }
        return result;
    }));
    routes.Add("forms.check_conditions", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        auto& conditions = Conditions(form);
        const auto items = Items(conditions);
        const auto index = OptionalIndex(arguments, "itemIndex");
        const auto excluded = OptionalIndex(arguments, "excludeFunction");
        if (index && excluded) {
            throw std::invalid_argument("Function exclusion applies to a whole list only.");
        }
        if (index && *index >= items.size()) {
            throw std::out_of_range("The condition index is outside the list.");
        }
        return WithForm(RequiredFormId(arguments, "subjectId"), [&](RE::TESForm& subject) {
            return WithForm(RequiredFormId(arguments, "targetId"), [&](RE::TESForm& target) {
                RE::ConditionCheckParams context{};
                context.actionRef = &RequireType<RE::TESObjectREFR>(subject);
                context.targetRef = &RequireType<RE::TESObjectREFR>(target);
                if (index) {
                    return items[*index]->IsTrue(context.actionRef, context.targetRef);
                }
                if (excluded) {
                    return conditions.IsTrueForAllButFunction(context, static_cast<RE::SCRIPT_OUTPUT>(*excluded));
                }
                return conditions(context.actionRef, context.targetRef);
            });
        });
    }));
});

}
}
