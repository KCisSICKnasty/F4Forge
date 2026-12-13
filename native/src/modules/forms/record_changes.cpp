#include "related_form.h"
#include <cmath>

namespace f4forge::forms {
namespace {

std::uint32_t ChangeMask(const DataValue& arguments, std::uint32_t maximum)
{
    const auto mask = ReadUnsigned(arguments.at("mask"), "mask", maximum);
    if (mask == 0) {
        throw std::invalid_argument("A nonzero change mask is required.");
    }
    return static_cast<std::uint32_t>(mask);
}

const FormComponent component("forms.record_changes", [](RouteSet& routes) {
    routes.Add("forms.add_change", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        return form.AddChange(ChangeMask(arguments, UINT32_MAX));
    }));
    routes.Add("forms.remove_change", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        form.RemoveChange(ChangeMask(arguments, UINT32_MAX));
        return true;
    }));
    routes.Add("forms.set_in_game_flags", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto mask = static_cast<std::uint16_t>(ChangeMask(arguments, UINT16_MAX));
        form.SetInGameFormFlags(mask, arguments.at("enabled").get<bool>());
        return form.inGameFormFlags;
    }));
    routes.Add("forms.set_altered", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        form.SetAltered(arguments.at("altered").get<bool>());
        return true;
    }));
    routes.Add("forms.set_auto_calc", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        auto& object = RequireType<RE::TESObject>(form);
        object.SetAutoCalc(arguments.at("enabled").get<bool>());
        return object.IsAutoCalc();
    }));
    routes.Add("forms.desirability", OnFormPair([](RE::TESForm& form, RE::TESForm& user, const DataValue&) {
        const auto result = form.GetDesirability(nullptr, &user);
        if (!std::isfinite(result)) {
            throw std::runtime_error("The engine returned a non-finite desirability.");
        }
        return result;
    }));
    routes.Add("forms.favor", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        const auto& object = RequireType<RE::TESBoundObject>(form);
        const auto owned = arguments.at("owned").get<bool>();
        const auto multiplier = arguments.at("moralityMultiplier").get<float>();
        if (!std::isfinite(multiplier)) {
            throw std::invalid_argument("The morality multiplier must be finite.");
        }
        return WithForm(RequiredFormId(arguments, "actorId"), [&](RE::TESForm& actor) {
            return WithForm(RequiredFormId(arguments, "targetId"), [&](RE::TESForm& target) {
                const auto result = object.CalculateDoFavor(&RequireType<RE::Actor>(actor), owned,
                    &RequireType<RE::TESObjectREFR>(target), multiplier);
                return std::to_underlying(result);
            });
        });
    }));
    routes.Add("forms.base_instance", OnForm([](RE::TESForm& form, const DataValue&) -> DataValue {
        const auto& object = RequireType<RE::TESBoundObject>(form);
        const auto* instance = object.GetBaseInstanceData();
        if (instance == nullptr) {
            return nullptr;
        }
        const auto weight = instance->GetWeight();
        if (!std::isfinite(weight)) {
            throw std::runtime_error("The engine returned a non-finite weight.");
        }
        return {{"weight", weight}, {"value", instance->GetValue()}, {"health", instance->GetHealth()}};
    }));
});

}
}
