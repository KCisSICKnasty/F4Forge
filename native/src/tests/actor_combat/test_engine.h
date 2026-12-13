#pragma once

#include "../../modules/actors/combat_routes.h"
#include <memory>

namespace fixture {

enum class State { kAlive, kDying, kDead, kUnconscious, kReanimate, kRecycle, kRestrained, kEssentialDown, kBleedout };

struct Actor {
    std::uint32_t lifeState = 0;
    bool active = true;
    bool player = false;
    bool protectedNpc = false;
    bool queued = false;
    bool attacked = false;
    bool cleared = false;
    bool inCover = true;
    bool inCombat = true;
    bool cooldownRequested = false;
    bool resetInventory = false;
    bool attached = false;
    bool sendEvent = false;
    bool instant = false;
    float health = 10;
    float damage = 0;
    Actor* source = nullptr;
    int requests = 0;

    bool GetUsesAttackPercents() const { return true; }
    std::uint8_t GetPowerAttackPercent(int code) const { return code == -3 ? 255 : 0; }
    void SetBeenAttacked(bool value) { attacked = value; }
    bool HasBeenAttacked() const { return attacked; }
    void ClearAttackStates() { cleared = true; }
    void ExitCover() { inCover = false; }
    void StopCombat() { inCombat = false; }
    bool IsInCombat() const { return inCombat; }
    void StartPowerAttackCoolDown() { cooldownRequested = true; }
    bool IsPowerAttackCoolingDown() const { return false; }
    bool IsDead(bool) const { return lifeState == 2; }
    void SetLifeState(State value) { lifeState = static_cast<std::uint32_t>(value); }

    void HandleHealthDamage(Actor* attacker, float value)
    {
        ++requests;
        source = attacker;
        damage = value;
        SetLifeState(State::kDead);
    }

    void Resurrect(bool reset, bool attach)
    {
        resetInventory = reset;
        attached = attach;
        SetLifeState(State::kAlive);
    }
};

struct Engine {
    using Actor = fixture::Actor;
    using ActorRef = std::shared_ptr<Actor>;
    using LifeState = State;
    using AttackType = int;
    static inline auto npc = std::make_shared<Actor>();
    static inline auto attacker = std::make_shared<Actor>();

    static ActorRef RequireActor(std::uint32_t id)
    {
        if (id != 20 && id != 21) {
            throw std::invalid_argument("Missing actor.");
        }
        return id == 20 ? npc : attacker;
    }

    static void RequireActive(Actor& actor)
    {
        if (!actor.active || actor.IsDead(false) || actor.queued) {
            throw std::runtime_error("Actor unavailable.");
        }
    }

    static void RequireNpc(Actor& actor)
    {
        if (actor.player || actor.queued) {
            throw std::runtime_error("NPC unavailable.");
        }
    }

    static bool CanDie(const Actor& actor) { return !actor.protectedNpc; }
    static float Health(const Actor& actor) { return actor.health; }
    static bool IsDeathQueued(const Actor& actor) { return actor.queued; }

    static void RequestDeath(Actor& actor, Actor* source, float damage, bool sendEvent, bool instant)
    {
        ++actor.requests;
        actor.source = source;
        actor.damage = damage;
        actor.sendEvent = sendEvent;
        actor.instant = instant;
        actor.queued = true;
    }
};

}
