#pragma once

#include "item_actions_routes.h"

namespace f4forge::actors::items {

// The engine searches its equipped items by key. UINT32_MAX means no slot.
inline std::uint32_t EquipIndex(const DataValue& input)
{
    return Unsigned(input, "equipIndex", UINT32_MAX - 1);
}

template<class Engine>
void RegisterLoadout(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;
    using Index = typename Engine::Index;

    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& input) -> DataValue {
            const auto generation = session.Require(forms::RequiredSession(input, "session"));
            const auto actor = Engine::RequireActor(forms::RequiredFormId(input, "formId"));
            Engine::RequireProcess(*actor);
            return handler(*actor, input, generation);
        });
    };

    add("actors.get_equipped_item", [](Actor& actor, const DataValue& input, std::uint64_t) {
        return Engine::ReadEquipped(actor, Index{EquipIndex(input)});
    });
    add("actors.get_current_ammo", [](Actor& actor, const DataValue& input, std::uint64_t generation) {
        auto* ammo = actor.GetCurrentAmmo(Index{EquipIndex(input)});
        return spatial::Describe<Engine>(ammo, generation);
    });
    add("actors.get_current_fire_location", [](Actor& actor, const DataValue& input, std::uint64_t) -> DataValue {
        const Index index{EquipIndex(input)};
        spatial::RequireLoaded3D(actor);
        typename Engine::Point point{};
        if (!Engine::HasWeapon(actor, index) || !actor.GetCurrentFireLocation(index, point)) {
            return nullptr;
        }
        return spatial::CopyPoint(point);
    });
    add("actors.set_hands_drawn", [](Actor& actor, const DataValue& input, std::uint64_t) {
        const auto draw = spatial::ReadBoolean(input, "draw");
        if (Engine::HandsDrawn(actor) != draw) {
            actor.DrawWeaponMagicHands(draw);
        }
        return true;
    });
    add("actors.set_gun_state", [](Actor& actor, const DataValue& input, std::uint64_t) {
        const auto state = static_cast<typename Engine::GunState>(Unsigned(input, "state", 8));
        if (!Engine::HandsDrawn(actor)) {
            throw std::runtime_error("The actor must be in a stable drawn state.");
        }
        actor.SetGunState(state, spatial::ReadBoolean(input, "enabled"));
        return true;
    });

    // Resolve the slot and check the exact inventory instance again on every write.
    const auto equipped = [&](std::string name, auto handler) {
        add(std::move(name), [handler](Actor& actor, const DataValue& input, std::uint64_t) -> DataValue {
            const Index index{EquipIndex(input)};
            const auto instance = inventory::ReadItemInstance(input);
            const auto weapon = Engine::RequireEquipped(actor, index, instance);
            return handler(actor, index, weapon, input);
        });
    };
    equipped("actors.set_current_ammo", [](Actor& actor, Index index, const auto&, const DataValue& input) {
        auto* ammo = Engine::RequireAmmo(RelatedId(input, "ammoFormId", "ammoSession"));
        actor.SetCurrentAmmo(index, ammo);
        return actor.GetCurrentAmmo(index) == ammo;
    });
    equipped("actors.set_current_ammo_count", [](Actor& actor, Index index, const auto&, const DataValue& input) {
        actor.SetCurrentAmmoCount(index, Unsigned(input, "count"));
        return true;
    });
    equipped("actors.reload_weapon", [](Actor& actor, Index index, const auto& weapon, const DataValue&) {
        return actor.ReloadWeapon(weapon, index);
    });
    equipped("actors.use_ammo", [](Actor& actor, Index index, const auto& weapon, const DataValue& input) {
        const auto shots = Unsigned(input, "shotCount");
        if (shots == 0) {
            throw std::invalid_argument("Shot count must be positive.");
        }
        return actor.UseAmmo(weapon, index, shots);
    });
    equipped("actors.attach_arrow", [](Actor& actor, Index index, const auto&, const DataValue&) {
        const auto biped = Engine::RequireBiped(actor, index);
        actor.AttachArrow(biped, index);
        return true;
    });
    equipped("actors.detach_arrow", [](Actor& actor, Index index, const auto&, const DataValue&) {
        const auto biped = Engine::RequireBiped(actor, index);
        actor.DetachArrow(biped, index);
        return true;
    });
    equipped("actors.reparent_weapon", [](Actor& actor, Index index, const auto& weapon, const DataValue& input) {
        const auto drawn = spatial::ReadBoolean(input, "drawn");
        if (Engine::HandsDrawn(actor) != drawn) {
            throw std::invalid_argument("The requested draw state no longer matches the actor.");
        }
        Engine::Reparent(actor, weapon, index, drawn);
        return true;
    });
}

}
