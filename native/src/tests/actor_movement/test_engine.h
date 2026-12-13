#pragma once

#include "../../modules/actors/movement_routes.h"
#include <memory>

namespace fixture {

struct Point {
    float x;
    float y;
    float z;
};

struct Node {
    std::string name = "Head";
    Point translation{10, 20, 30};

    const std::string& GetName() const { return name; }
    Point GetWorldTranslate() const { return translation; }
    Point GetLocalTranslate() const { return translation; }
};

struct Controller {
    std::uint32_t filter = UINT32_MAX;
    std::uint32_t flags = 0;
};

struct Actor {
    std::shared_ptr<Node> root = std::make_shared<Node>();
    std::shared_ptr<Controller> controller;
    bool active = true;
    bool player = false;
    bool movement = true;
    bool inCombat = false;
    bool disabled = false;
    bool graphDriven = false;
    bool replaceController = false;
    bool replaceRoot = false;
    float alpha = 1;
    int adjustments = 0;

    Node* Get3D() const { return root.get(); }
    std::uint32_t GetCurrentCollisionGroup() const { return 42; }
    bool IsInCombat() const { return inCombat; }
    void SetAvoidanceDisabled(bool value) { disabled = value; }
    void UpdateMotionDrivenState() { graphDriven = true; }
    void UpdateAlpha() { alpha = 0.25f; }
    float GetAlpha() const { return alpha; }

    Node* GetClosestBone(Point impact, Point direction)
    {
        if (replaceRoot) {
            root = std::make_shared<Node>();
        }
        if (impact.x == 2 && direction.z == -3) {
            return root.get();
        }
        return nullptr;
    }

    void ModifyMovementData(float delta, Point& move, Point& angle)
    {
        ++adjustments;
        move.x *= delta;
        angle.z += delta;
    }

    void UpdateCharacterControllerSimulationSettings(Controller& current)
    {
        current.flags |= 1;
    }

    void UpdateFadeSettings(Controller* current)
    {
        if (replaceController) {
            controller = std::make_shared<Controller>();
        }
        current->flags |= 2;
    }

    void UpdateCombatControllerSettings()
    {
        controller->flags |= 4;
    }

    void UpdateActor3DPosition()
    {
        if (replaceRoot) {
            root = std::make_shared<Node>();
        }
        root->translation = {7, 8, 9};
    }
};

struct Engine {
    using Actor = fixture::Actor;
    using Point = fixture::Point;
    static inline auto npc = std::make_shared<Actor>();

    static std::shared_ptr<Actor> RequireActor(std::uint32_t id)
    {
        if (id != 20) {
            throw std::invalid_argument("Missing actor.");
        }
        return npc;
    }

    static void RequireActive(Actor& actor)
    {
        if (!actor.active || !actor.root) {
            throw std::runtime_error("Inactive actor.");
        }
    }

    static void RequireNpc(Actor& actor)
    {
        if (actor.player) {
            throw std::runtime_error("Expected an NPC.");
        }
    }

    static void RequireMovementController(Actor& actor)
    {
        if (!actor.movement) {
            throw std::runtime_error("Missing movement controller.");
        }
    }

    static auto Root(Actor& actor) { return actor.root; }
    static auto LoadedScene(Actor& actor) { return actor.root; }
    static auto Controller(Actor& actor) { return actor.controller; }
    static std::uint32_t ReadFilter(const fixture::Controller& current) { return current.filter; }
    static int AvoidanceResult(Actor&) { return 1; }

    static f4forge::DataValue MotionState(Actor& actor)
    {
        RequireActive(actor);
        return {{"allowRotation", false}, {"graphDriven", actor.graphDriven}};
    }
};

}
