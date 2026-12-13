#pragma once

#include "social_routes.h"
#include <cmath>
#include <utility>

namespace f4forge::actors::combat {

using social::Request;

template<class Engine>
auto LifeState(const typename Engine::Actor& actor)
{
    using State = typename Engine::LifeState;
    if (actor.lifeState > static_cast<std::uint32_t>(State::kBleedout)) {
        throw std::runtime_error("Unknown actor life state.");
    }
    return static_cast<State>(actor.lifeState);
}

template<class Engine>
auto ChangeLifeState(typename Engine::Actor& actor, const Request& request)
{
    using State = typename Engine::LifeState;
    const auto read = [&](const char* name) {
        const auto maximum = std::to_underlying(State::kBleedout);
        return static_cast<State>(forms::ReadUnsigned(request.arguments.at(name), name, maximum));
    };
    const auto expected = read("expected");
    const auto state = read("state");
    const auto reversible = [](State value) {
        return value == State::kUnconscious || value == State::kRestrained;
    };
    if (!(expected == State::kAlive && reversible(state)) &&
        !(reversible(expected) && state == State::kAlive)) {
        throw std::invalid_argument("Unsupported actor life state transition.");
    }

    Engine::RequireNpc(actor);
    if (LifeState<Engine>(actor) != expected) {
        throw std::runtime_error("The actor's life state changed.");
    }
    actor.SetLifeState(state);
    return LifeState<Engine>(actor);
}

template<class Engine, class Action>
DataValue ProcessDeath(typename Engine::Actor& actor, const Request& request, Action action)
{
    using State = typename Engine::LifeState;
    Engine::RequireNpc(actor);
    if (LifeState<Engine>(actor) != State::kAlive || !Engine::CanDie(actor)) {
        throw std::runtime_error("Expected a living, unprotected NPC.");
    }
    const auto damage = spatial::ReadNumber(request.arguments, "damage");
    if (damage < 0) {
        throw std::invalid_argument("Damage must be nonnegative.");
    }

    // Hold the source reference until the engine has copied its handle.
    typename Engine::ActorRef attacker;
    const auto& input = request.arguments;
    if (!input.at("attackerFormId").is_null() || !input.at("attackerSession").is_null()) {
        attacker = Engine::RequireActor(request.Related("attackerFormId", "attackerSession"));
    }
    action(attacker.get(), damage);

    // The job can run inline or replace the process. Read both fields afresh.
    return {{"lifeState", LifeState<Engine>(actor)}, {"queued", Engine::IsDeathQueued(actor)}};
}

template<class Engine>
void RegisterRoutes(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;
    using State = typename Engine::LifeState;
    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& input) -> DataValue {
            const auto generation = session.Require(forms::RequiredSession(input, "session"));
            const auto actor = Engine::RequireActor(forms::RequiredFormId(input, "formId"));
            return handler(*actor, Request{input, generation});
        });
    };

    add("actors.uses_attack_percents", [](Actor& actor, const Request&) {
        return actor.GetUsesAttackPercents();
    });
    add("actors.get_power_attack_percent", [](Actor& actor, const Request& request) {
        const auto code = social::ReadSigned(request.arguments, "attackTypeCode");
        return actor.GetPowerAttackPercent(static_cast<typename Engine::AttackType>(code));
    });
    add("actors.get_life_state", [](Actor& actor, const Request&) {
        return LifeState<Engine>(actor);
    });

    const auto addActive = [&](std::string name, auto handler) {
        add(std::move(name), [handler](Actor& actor, const Request& request) {
            Engine::RequireActive(actor);
            return handler(actor, request);
        });
    };
    addActive("actors.set_been_attacked", [](Actor& actor, const Request& request) {
        actor.SetBeenAttacked(request.Flag("attacked"));
        return actor.HasBeenAttacked();
    });
    addActive("actors.clear_attack_states", [](Actor& actor, const Request&) {
        actor.ClearAttackStates();
        return true;
    });
    addActive("actors.exit_cover", [](Actor& actor, const Request&) {
        actor.ExitCover();
        return true;
    });
    addActive("actors.stop_combat", [](Actor& actor, const Request&) {
        actor.StopCombat();
        return !actor.IsInCombat();
    });
    addActive("actors.start_power_attack_cooldown", [](Actor& actor, const Request&) {
        actor.StartPowerAttackCoolDown();
        return actor.IsPowerAttackCoolingDown();
    });
    addActive("actors.set_life_state", ChangeLifeState<Engine>);
    addActive("actors.handle_health_damage", [](Actor& actor, const Request& request) {
        return ProcessDeath<Engine>(actor, request, [&](Actor* attacker, float damage) {
            const auto health = Engine::Health(actor);
            if (!std::isfinite(health) || health > 0) {
                throw std::runtime_error("Health damage handling requires nonpositive health.");
            }
            actor.HandleHealthDamage(attacker, damage);
        });
    });
    addActive("actors.request_death", [](Actor& actor, const Request& request) {
        const auto sendEvent = request.Flag("sendEvent");
        const auto ragdollInstant = request.Flag("ragdollInstant");
        return ProcessDeath<Engine>(actor, request, [&](Actor* attacker, float damage) {
            Engine::RequestDeath(actor, attacker, damage, sendEvent, ragdollInstant);
        });
    });
    add("actors.resurrect", [](Actor& actor, const Request& request) {
        Engine::RequireNpc(actor);
        if (LifeState<Engine>(actor) != State::kDead || !actor.IsDead(false)) {
            throw std::runtime_error("Only a dead NPC can be resurrected.");
        }
        const auto resetInventory = request.Flag("resetInventory");
        const auto attach3D = request.Flag("attach3D");
        actor.Resurrect(resetInventory, attach3D);
        return LifeState<Engine>(actor);
    });
}

}
