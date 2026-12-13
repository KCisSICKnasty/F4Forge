#pragma once

#include "../forms/routes.h"
#include "spatial_values.h"
#include <limits>
#include <optional>
#include <utility>

namespace f4forge::actors::progression {

inline std::uint32_t RelatedId(const DataValue& arguments, std::uint64_t generation,
    const char* idName, const char* sessionName)
{
    if (forms::RequiredSession(arguments, sessionName) != generation) {
        throw std::invalid_argument(std::string(idName) + " belongs to another game session.");
    }
    return forms::RequiredFormId(arguments, idName);
}

inline std::optional<std::uint32_t> OptionalId(const DataValue& arguments, std::uint64_t generation,
    const char* idName, const char* sessionName)
{
    if (arguments.at(idName).is_null() && arguments.at(sessionName).is_null()) {
        return std::nullopt;
    }
    return RelatedId(arguments, generation, idName, sessionName);
}

inline std::uint8_t EntryPoint(const DataValue& arguments)
{
    return static_cast<std::uint8_t>(forms::ReadUnsigned(arguments.at("entryPoint"), "entryPoint", 0x9D));
}

inline float CheckedValue(float value)
{
    if (!std::isfinite(value)) {
        throw std::runtime_error("The engine returned a non-finite actor value.");
    }
    return value;
}

template<class Engine>
void RegisterRoutes(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;

    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& arguments) -> DataValue {
            const auto generation = session.Require(forms::RequiredSession(arguments, "session"));
            const auto actor = Engine::ResolveActor(forms::RequiredFormId(arguments, "formId"));
            if (!actor) {
                throw std::invalid_argument("Expected a live actor reference.");
            }
            return handler(*actor, arguments, generation);
        });
    };

    const auto perk = [](const DataValue& arguments, std::uint64_t generation) {
        return Engine::RequirePerk(RelatedId(arguments, generation, "perkFormId", "perkSession"));
    };
    add("actors.get_perk_rank", [perk](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        return actor.GetPerkRank(perk(arguments, generation));
    });
    add("actors.has_perk_entries", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        return actor.HasPerkEntries(EntryPoint(arguments));
    });
    add("actors.get_perk_entries", [](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        return Engine::ReadEntries(actor, EntryPoint(arguments), generation);
    });
    add("actors.add_perk", [perk](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        const auto rank = forms::ReadUnsigned(arguments.at("rank"), "rank", 255);
        actor.AddPerk(perk(arguments, generation), static_cast<std::uint8_t>(rank));
        return true;
    });
    add("actors.remove_perk", [perk](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        actor.RemovePerk(perk(arguments, generation));
        return true;
    });
    add("actors.apply_perks_from_base", [](Actor& actor, const DataValue&, std::uint64_t) {
        actor.ApplyPerksFromBase();
        return true;
    });

    add("actors.can_use_idle", [](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        const auto id = RelatedId(arguments, generation, "idleFormId", "idleSession");
        return actor.CanUseIdle(Engine::RequireIdle(id));
    });
    add("actors.check_cast", [](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        const auto id = RelatedId(arguments, generation, "itemFormId", "itemSession");
        const auto dualCast = spatial::ReadBoolean(arguments, "dualCast");
        // The current CommonLib declares the enum without its enumerators.
        using Reason = typename Engine::CastReason;
        constexpr auto unset = static_cast<Reason>((std::numeric_limits<int>::min)());
        Reason reason = unset;
        const auto allowed = actor.CheckCast(Engine::RequireMagicItem(id), dualCast, &reason);
        DataValue code = nullptr;
        if (!allowed && reason != unset) {
            code = std::to_underlying(reason);
        }
        return DataValue{{"canCast", allowed}, {"reasonCode", code}};
    });

    const auto value = [](const DataValue& arguments, std::uint64_t generation) {
        return Engine::RequireValue(RelatedId(arguments, generation, "actorValueFormId", "actorValueSession"));
    };
    add("actors.check_damage_modifier", [value](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        const auto delta = spatial::ReadNumber(arguments, "delta");
        return CheckedValue(actor.CheckClampDamageModifier(*value(arguments, generation), delta));
    });
    add("actors.check_temporary_modifiers", [](Actor& actor, const DataValue&, std::uint64_t) {
        actor.CheckTempModifiers();
        return true;
    });
    add("actors.reward_experience", [](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        const auto amount = spatial::ReadNumber(arguments, "amount");
        if (amount < 0) {
            throw std::invalid_argument("Experience must be nonnegative.");
        }
        const auto direct = spatial::ReadBoolean(arguments, "direct");
        const auto target = Engine::Reference(OptionalId(arguments, generation, "actionTargetFormId", "actionTargetSession"));
        const auto weapon = Engine::Reference(OptionalId(arguments, generation, "killWeaponFormId", "killWeaponSession"));
        actor.RewardExperience(amount, direct, target.get(), weapon.get());
        return true;
    });
    add("actors.use_skill", [value](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        const auto amount = spatial::ReadNumber(arguments, "amount");
        const auto source = OptionalId(arguments, generation, "sourceFormId", "sourceSession");
        Engine::UseSkill(actor, value(arguments, generation), amount, source);
        return true;
    });
    add("actors.modify_special", [value](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        const auto delta = spatial::ReadNumber(arguments, "delta");
        auto& info = *value(arguments, generation);
        Engine::RequireSpecial(info);
        const auto original = CheckedValue(actor.GetBaseActorValue(info));
        if (!std::isfinite(original + delta)) {
            throw std::invalid_argument("The resulting SPECIAL value must be finite.");
        }
        // The engine owns SPECIALModifiedCallback. Replaying it here would notify dependents twice.
        if (delta != 0) {
            actor.ModBaseActorValue(info, delta);
        }
        return CheckedValue(actor.GetBaseActorValue(info));
    });
}

}
