#pragma once

#include "../../modules/actors/perk_entry_list.h"
#include <optional>
#include <stdexcept>

namespace RE {
class BGSPerkEntry {};
}

namespace fixture {

using f4forge::DataValue;

enum class CastReason { Blocked = 17 };

struct Form {
    std::uint32_t id;
};

struct Actor {
    std::uint8_t rank = 0;
    int applications = 0;
    int modifierChecks = 0;
    int changes = 0;
    float attribute = 5;
    float experience = 0;
    float skill = 0;
    bool reportFailure = true;

    std::uint8_t GetPerkRank(Form*) const { return rank; }
    bool HasPerkEntries(std::uint8_t point) const { return point == 157; }
    void AddPerk(Form*, std::uint8_t value) { rank = value; }
    void RemovePerk(Form*) { rank = 0; }
    void ApplyPerksFromBase() { ++applications; }
    void CheckTempModifiers() { ++modifierChecks; }
    bool CanUseIdle(Form* idle) const { return idle->id == 2; }
    float CheckClampDamageModifier(Form&, float delta) const { return delta / 2; }
    float GetBaseActorValue(Form&) const { return attribute; }

    void ModBaseActorValue(Form&, float delta)
    {
        ++changes;
        attribute += delta;
    }

    bool CheckCast(Form*, bool dualCast, CastReason* reason) const
    {
        if (reportFailure) {
            *reason = CastReason::Blocked;
        }
        return !dualCast;
    }

    void RewardExperience(float amount, bool direct, Form* target, Form* weapon)
    {
        if (direct && target != nullptr && target->id == 6 && weapon == nullptr) {
            experience += amount;
        }
    }
};

struct Engine {
    using Actor = fixture::Actor;
    using CastReason = fixture::CastReason;

    static inline Actor player;
    static inline Form perk{1};
    static inline Form idle{2};
    static inline Form magic{3};
    static inline Form special{4};
    static inline Form skill{5};

    static Actor* ResolveActor(std::uint32_t id) { return id == 20 ? &player : nullptr; }

    static Form* Require(std::uint32_t id, Form& form)
    {
        if (id != form.id) {
            throw std::invalid_argument("Incorrect form type.");
        }
        return &form;
    }

    static Form* RequirePerk(std::uint32_t id) { return Require(id, perk); }
    static Form* RequireIdle(std::uint32_t id) { return Require(id, idle); }
    static Form* RequireMagicItem(std::uint32_t id) { return Require(id, magic); }
    static Form* RequireValue(std::uint32_t id) { return Require(id, id == 4 ? special : skill); }

    static std::shared_ptr<Form> Reference(std::optional<std::uint32_t> id)
    {
        if (!id) {
            return nullptr;
        }
        if (*id != 6) {
            throw std::invalid_argument("Expected the fixture reference.");
        }
        return std::make_shared<Form>(*id);
    }

    static void UseSkill(Actor& actor, Form* value, float amount, std::optional<std::uint32_t> source)
    {
        if (value != &skill || source != 6) {
            throw std::invalid_argument("Unexpected skill or source.");
        }
        actor.skill += amount;
    }

    static void RequireSpecial(const Form& form)
    {
        if (&form != &special) {
            throw std::invalid_argument("Expected the fixture attribute.");
        }
    }

    static DataValue ReadEntries(Actor&, std::uint8_t point, std::uint64_t generation)
    {
        RE::BGSPerkEntry first;
        RE::BGSPerkEntry second;
        RE::PerkEntryVisitor visitor;
        if (point == 157) {
            visitor.Visit(&second);
            visitor.Visit(&first);
            visitor.Visit(&second);
        }
        f4forge::actors::progression::PerkEntryList entries(visitor);
        entries.Match(&first, 1, 0);
        entries.Match(&second, 1, 1);
        return entries.Snapshot(generation);
    }
};

}
