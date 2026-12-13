#pragma once

#include "channel.h"
#include <memory>

namespace fixture {

struct Point {
    float x;
    float y;
    float z;
};

struct Actor;

struct Handle {
    std::weak_ptr<Actor> target;

    explicit operator bool() const { return !target.expired(); }
    std::shared_ptr<Actor> get() const { return target.lock(); }
};

struct Form {
    std::uint32_t id;
    bool deleted = false;

    bool IsDeleted() const { return deleted; }
    std::uint32_t GetFormID() const { return id; }
};

struct Actor : Form {
    explicit Actor(std::uint32_t formId) : Form{formId} {}

    Point position{1, 2, 3};
    float heading = 0.25f;
    float alpha = 1;
    bool loaded = true;
    bool controllerUpdated = true;
    bool sneaking = false;
    bool refracting = false;
    float power = 0;
    int startingPositionCalls = 0;
    Form body{50};
    Handle mount;
    Handle lastMount;

    const Actor* Get3D() const { return loaded ? this : nullptr; }
    float GetHeading() const { return heading; }
    float GetEyeHeading() const { return 0.5f; }
    float GetCurrentEyeLevel() const { return 12.5f; }
    float GetAlpha() const { return alpha; }
    bool Get3DUpdateFlag(std::uint32_t flag) const { return flag == 2048; }
    Form* GetBodyPartData() { return &body; }
    Handle GetMountHandle() const { return mount; }
    Handle QLastRiddenMount() const { return lastMount; }

    void GetEyeAngles(float& horizontal, float& vertical) const
    {
        horizontal = 0.5f;
        vertical = -0.25f;
    }

    void GetEyeVector(Point& origin, Point& direction, bool cameraOffset) const
    {
        origin = {1, 2, cameraOffset ? 10.0f : 3.0f};
        direction = {0, 0, -1};
    }

    void GetAimVector(Point& direction) const
    {
        direction = {1, 0, 0};
    }

    Point CalculateLOSLocation(std::uint32_t location) const
    {
        return {1, 2, static_cast<float>(location)};
    }

    bool IsAtPoint(const Point& point, float radius, bool expandRadius, bool testHeight) const
    {
        return point.x == 3 && point.y == 2 && point.z == 1 && radius == 4 && expandRadius && !testHeight;
    }

    void SetHeading(float value) { heading = value; }
    void SetAlpha(float value) { alpha = value; }
    void SetLastRiddenMount(Handle value) { lastMount = value; }
    void SetActorStartingPosition() { ++startingPositionCalls; }

    bool SetSneaking(bool value)
    {
        sneaking = value;
        return false;
    }

    void SetRefraction(bool enabled, float strength)
    {
        refracting = enabled;
        power = strength;
    }

    void SetPosition(const Point& value, bool updateController)
    {
        position = value;
        controllerUpdated = updateController;
    }
};

struct Engine {
    using Actor = fixture::Actor;
    using Point = fixture::Point;
    using Handle = fixture::Handle;
    using Location = std::uint32_t;
    using UpdateFlag = std::uint32_t;

    static inline auto player = std::make_shared<Actor>(20);
    static inline auto mount = std::make_shared<Actor>(21);
    static inline auto previous = std::make_shared<Actor>(22);

    static std::shared_ptr<Actor> Resolve(std::uint32_t id)
    {
        for (const auto& actor : {player, mount, previous}) {
            if (actor->GetFormID() == id && !actor->IsDeleted()) {
                return actor;
            }
        }
        return nullptr;
    }

    static Handle GetHandle(Actor* actor)
    {
        return {Resolve(actor->GetFormID())};
    }

    static f4forge::DataValue Describe(Form* form)
    {
        return {{"formId", form->GetFormID()}};
    }
};

}
