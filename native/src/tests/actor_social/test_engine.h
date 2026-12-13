#pragma once

#include "channel.h"
#include <memory>
#include <stdexcept>

namespace fixture {

struct Form {
    bool deleted = false;
    bool IsDeleted() const { return deleted; }
};

struct Point {
    float x;
    float y;
    float z;
};

enum class DetectionType { Unknown, Visual, Sound };

struct Detection {
    struct Levels {
        std::int16_t visualLevel = -1000;
        std::int16_t soundLevel = -1000;
    } detectionLevel;
    DetectionType detectionType = DetectionType::Unknown;
    Point detectedLocation{};
    bool LOS = false;
    bool LOS360 = false;
    bool targetObserved = false;
};

struct Actor {
    Form* faction = nullptr;
    Form* style = nullptr;
    int* group = nullptr;
    bool active = true;
    bool violent = false;
    std::uint32_t gold = 0;
    std::int32_t lastChange = 0;
    bool jailed = false;
    bool paid = false;
    bool served = false;
    float detectionTime = -1;

    bool IsInFaction(Form* value) const { return faction == value; }
    Form* GetCrimeTrackingFaction() const { return faction; }
    Form* GetCombatStyle() const { return style; }
    int* GetCombatGroup() const { return group; }
    bool GetHostileToActor(Actor* other) const { return other != this; }
    bool CheckValidTarget(Actor& other) const { return &other != this; }
    std::uint32_t GetCrimeGoldValue(Form*) const { return gold; }

    void SetCrimeGoldValue(Form*, bool category, std::uint32_t amount)
    {
        violent = category;
        gold = amount;
    }

    std::uint32_t ModCrimeGoldValue(Form*, bool category, std::int32_t change)
    {
        violent = category;
        lastChange = change;
        return gold;
    }

    void RemoveCrimeGoldValue(Form*, bool category, std::int32_t amount)
    {
        violent = category;
        lastChange = amount;
    }

    void TrespassAlarm(Actor*, Form*, std::int32_t crime)
    {
        lastChange = crime;
    }

    void GoToPrison(Form*, bool removeItems, bool realJail)
    {
        jailed = !removeItems && realJail;
    }

    void PayFine(Form*, bool move, bool confiscate)
    {
        paid = move && !confiscate;
    }

    void ServePrisonTime() { served = true; }

    void ForceDetect(Actor*, bool force, float time)
    {
        detectionTime = force ? time : 0;
    }

    void CalculateDetectionFormula(Actor*, Detection* result)
    {
        result->detectionLevel.soundLevel = 8;
        result->detectionType = DetectionType::Sound;
        result->detectedLocation = {1, -2, 3};
        result->LOS360 = true;
        result->targetObserved = true;
    }
};

struct Engine {
    using Actor = fixture::Actor;
    static inline auto player = std::make_shared<Actor>();
    static inline auto npc = std::make_shared<Actor>();
    static inline Form faction;
    static inline Form style;

    static std::shared_ptr<Actor> RequireActor(std::uint32_t id)
    {
        if (id == 20) {
            return player;
        }
        if (id == 21) {
            return npc;
        }
        throw std::invalid_argument("Invalid actor.");
    }

    static std::shared_ptr<Actor> RequireReference(std::uint32_t id)
    {
        return RequireActor(id);
    }

    static Form* RequireFaction(std::uint32_t id)
    {
        if (id != 42) {
            throw std::invalid_argument("Invalid faction.");
        }
        return &faction;
    }

    static Form* RequireOwner(std::uint32_t id) { return RequireFaction(id); }

    static f4forge::DataValue Describe(Form* form)
    {
        return {{"type", form == &faction ? "FACT" : "CSTY"}};
    }

    static void RequirePlayer(Actor& actor)
    {
        if (&actor != player.get()) {
            throw std::invalid_argument("Player required.");
        }
    }

    static void RequireJail(Actor& actor, Form&, bool) { RequirePlayer(actor); }
    static void RequireFine(Actor& actor, Form&, bool, bool) { RequirePlayer(actor); }

    static void RequireSentence(Actor& actor)
    {
        RequirePlayer(actor);
        if (!actor.jailed) {
            throw std::runtime_error("No sentence.");
        }
    }

    static void RequireActive(Actor& actor, Actor& target)
    {
        if (!actor.active || !target.active) {
            throw std::runtime_error("Actor is not active.");
        }
    }

    static Detection InitialDetection() { return {}; }
};

}
