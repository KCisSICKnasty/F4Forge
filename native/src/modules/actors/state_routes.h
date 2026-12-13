#pragma once

#include "../forms/routes.h"
#include <cmath>
#include <stdexcept>
#include <type_traits>
#include <utility>

namespace f4forge::actors {

template<class Actor, class Getter>
auto ReadActorState(Actor& actor, Getter getter)
{
    const auto value = (actor.*getter)();
    if constexpr (std::is_floating_point_v<decltype(value)>) {
        if (!std::isfinite(value)) {
            throw std::runtime_error("The engine returned a non-finite actor state value.");
        }
    }
    return value;
}

// Use the same route definitions for engine actors and standalone test actors.
// The resolver retains the native reference until the result has been copied.
template<class Actor, class Resolve, class Describe>
void RegisterStateRoutes(forms::RouteSet& routes, forms::Session& session, Resolve resolve, Describe describe)
{
    const auto add = [&](std::string name, auto read) {
        routes.Add(std::move(name), [&session, resolve, read](const DataValue& arguments) -> DataValue {
            const auto generation = session.Require(forms::RequiredSession(arguments, "session"));
            const auto id = forms::RequiredFormId(arguments, "formId");
            const auto actor = resolve(id);
            if (!actor) {
                throw std::invalid_argument("Expected a live actor reference: " + std::to_string(id));
            }
            return read(*actor, generation);
        });
    };

    add("actors.get_npc", [describe](Actor& actor, std::uint64_t generation) {
        auto snapshot = describe(actor.GetNPC());
        if (!snapshot.is_null()) {
            snapshot["session"] = generation;
        }
        return snapshot;
    });

    add("actors.get_sex", [](Actor& actor, std::uint64_t) {
        const auto sex = actor.GetSex();
        using Sex = decltype(actor.GetSex());
        if (sex != Sex::kMale && sex != Sex::kFemale && sex != Sex::kNone) {
            throw std::runtime_error("The engine returned an unknown actor sex.");
        }
        return std::to_underlying(sex);
    });

    const auto addValue = [&](std::string name, auto getter) {
        add(std::move(name), [getter](Actor& actor, std::uint64_t) {
            return ReadActorState(actor, getter);
        });
    };

    addValue("actors.get_level", &Actor::GetLevel);
    addValue("actors.is_ghost", &Actor::GetGhost);
    addValue("actors.is_visible", &Actor::IsVisible);
    addValue("actors.is_sneaking", &Actor::IsSneaking);
    addValue("actors.is_jumping", &Actor::IsJumping);
    addValue("actors.is_in_combat", &Actor::IsInCombat);
    addValue("actors.has_been_attacked", &Actor::HasBeenAttacked);
    addValue("actors.is_following", &Actor::IsFollowing);
    addValue("actors.is_crippled", &Actor::IsCrippled);
    addValue("actors.is_quadruped", &Actor::IsQuadruped);
    addValue("actors.get_mobility_crippled", &Actor::GetMobilityCrippled);
    addValue("actors.get_acrobatics", &Actor::GetAcrobatics);
    addValue("actors.get_cannibal", &Actor::GetCannibal);
    addValue("actors.get_vampire_feed", &Actor::GetVampireFeed);
    addValue("actors.cached_owner_is_npc", &Actor::CalculateCachedOwnerIsNPC);
    addValue("actors.cached_owner_is_undead", &Actor::CalculateCachedOwnerIsUndead);
    addValue("actors.cached_owner_is_in_combatant_faction", &Actor::CalculateCachedOwnerIsInCombatantFaction);
    addValue("actors.can_interpolate_animation", &Actor::GetAnimationCanBeInterpolated);
    addValue("actors.should_do_character_update", &Actor::ShouldDoCharacterUpdate);
    addValue("actors.should_pivot_to_face_camera", &Actor::ShouldPivotToFaceCamera);
    addValue("actors.should_handle_equip_now", &Actor::ShouldHandleEquipNow);
    addValue("actors.is_power_attack_cooling_down", &Actor::IsPowerAttackCoolingDown);

    const auto addMovement = [&](std::string name, auto getter) {
        add(std::move(name), [getter](Actor& actor, std::uint64_t) {
            if (actor.currentProcess == nullptr) {
                throw std::runtime_error("Actor movement queries require an active AI process.");
            }
            return ReadActorState(actor, getter);
        });
    };

    addMovement("actors.is_path_valid", &Actor::IsPathValid);
    addMovement("actors.is_pathing", &Actor::IsPathing);
    addMovement("actors.is_pathing_complete", &Actor::IsPathingComplete);
    addMovement("actors.get_desired_speed", &Actor::GetDesiredSpeed);
}

}
