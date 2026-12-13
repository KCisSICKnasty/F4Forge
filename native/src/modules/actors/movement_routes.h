#pragma once

#include "spatial_routes.h"
#include <utility>

namespace f4forge::actors::movement {

template<class Engine>
DataValue ClosestBone(typename Engine::Actor& actor, const DataValue& input)
{
    using Point = typename Engine::Point;
    const auto impact = spatial::ReadPoint<Point>(input.at("impactLocation"));
    const auto direction = spatial::ReadPoint<Point>(input.at("movementDirection"));
    // The engine normalizes this vector using a single-precision squared length.
    const auto squared = direction.x * direction.x + direction.y * direction.y + direction.z * direction.z;
    if (!std::isnormal(squared)) {
        throw std::invalid_argument("Expected a nonzero direction with a finite squared length.");
    }
    const auto scene = Engine::LoadedScene(actor);
    if (!scene) {
        throw std::runtime_error("Bone lookup requires loaded actor 3D.");
    }
    const auto* bone = actor.GetClosestBone(impact, direction);
    if (Engine::LoadedScene(actor).get() != scene.get()) {
        throw std::runtime_error("The actor's 3D changed during bone lookup.");
    }
    if (!bone) {
        return nullptr;
    }
    return {{"name", std::string(bone->GetName().c_str())},
        {"worldPosition", spatial::CopyPoint(bone->GetWorldTranslate())}};
}

template<class Engine>
DataValue ModifyMovement(typename Engine::Actor& actor, const DataValue& input)
{
    using Point = typename Engine::Point;
    const auto delta = spatial::ReadNumber(input, "deltaSeconds");
    if (delta <= 0) {
        throw std::invalid_argument("The movement time step must be positive.");
    }
    auto move = spatial::ReadPoint<Point>(input.at("moveDelta"));
    auto angle = spatial::ReadPoint<Point>(input.at("angleDelta"));
    actor.ModifyMovementData(delta, move, angle);
    return {{"moveDelta", spatial::CopyPoint(move)}, {"angleDelta", spatial::CopyPoint(angle)}};
}

template<class Engine, class Update>
std::uint32_t UpdateController(typename Engine::Actor& actor, Update update)
{
    // Hold a strong reference during dispatch. A replacement must not inherit
    // the result of an operation performed on the previous controller.
    const auto controller = Engine::Controller(actor);
    if (!controller) {
        throw std::runtime_error("A character controller is required.");
    }
    update(actor, *controller);
    if (Engine::Controller(actor).get() != controller.get()) {
        throw std::runtime_error("The actor's character controller changed during the update.");
    }
    return controller->flags;
}

template<class Engine>
void RegisterRoutes(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;
    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& input) -> DataValue {
            session.Require(forms::RequiredSession(input, "session"));
            const auto actor = Engine::RequireActor(forms::RequiredFormId(input, "formId"));
            return handler(*actor, input);
        });
    };

    add("actors.get_collision_filter", [](Actor& actor, const DataValue&) -> DataValue {
        const auto controller = Engine::Controller(actor);
        if (!controller) {
            return nullptr;
        }
        return {{"raw", Engine::ReadFilter(*controller)}};
    });
    add("actors.get_current_collision_group", [](Actor& actor, const DataValue&) {
        return actor.GetCurrentCollisionGroup();
    });
    add("actors.get_closest_bone", ClosestBone<Engine>);
    add("actors.get_controller_flags", [](Actor& actor, const DataValue&) -> DataValue {
        const auto controller = Engine::Controller(actor);
        if (!controller) {
            return nullptr;
        }
        return controller->flags;
    });
    add("actors.get_motion_state", [](Actor& actor, const DataValue&) {
        return Engine::MotionState(actor);
    });
    add("actors.set_avoidance_disabled", [](Actor& actor, const DataValue& input) {
        const auto disabled = spatial::ReadBoolean(input, "disabled");
        Engine::RequireActive(actor);
        Engine::RequireMovementController(actor);
        const auto result = Engine::AvoidanceResult(actor);
        actor.SetAvoidanceDisabled(disabled);
        return result;
    });

    const auto addNpc = [&](std::string name, auto handler) {
        add(std::move(name), [handler](Actor& actor, const DataValue& input) {
            Engine::RequireActive(actor);
            Engine::RequireNpc(actor);
            return handler(actor, input);
        });
    };
    addNpc("actors.modify_movement_data", ModifyMovement<Engine>);
    addNpc("actors.update_controller_simulation_settings", [](Actor& actor, const DataValue&) {
        return UpdateController<Engine>(actor, [](Actor& npc, auto& controller) {
            npc.UpdateCharacterControllerSimulationSettings(controller);
        });
    });
    addNpc("actors.update_fade_settings", [](Actor& actor, const DataValue&) {
        return UpdateController<Engine>(actor, [](Actor& npc, auto& controller) {
            npc.UpdateFadeSettings(&controller);
        });
    });
    addNpc("actors.update_combat_controller_settings", [](Actor& actor, const DataValue&) {
        if (!actor.IsInCombat()) {
            throw std::runtime_error("Combat controller settings require an NPC in combat.");
        }
        return UpdateController<Engine>(actor, [](Actor& npc, auto&) {
            npc.UpdateCombatControllerSettings();
        });
    });
    addNpc("actors.update_motion_driven_state", [](Actor& actor, const DataValue&) {
        Engine::RequireMovementController(actor);
        actor.UpdateMotionDrivenState();
        return Engine::MotionState(actor);
    });
    addNpc("actors.update_3d_position", [](Actor& actor, const DataValue&) {
        const auto root = Engine::Root(actor);
        if (!root) {
            throw std::runtime_error("The NPC scene root is unavailable.");
        }
        actor.UpdateActor3DPosition();
        if (actor.Get3D() != root.get()) {
            throw std::runtime_error("The actor's 3D changed during the update.");
        }
        return spatial::CopyPoint(root->GetLocalTranslate());
    });
    addNpc("actors.update_alpha", [](Actor& actor, const DataValue&) {
        actor.UpdateAlpha();
        Engine::RequireActive(actor);
        return spatial::CheckedResult(actor.GetAlpha());
    });
}

}
