#pragma once

#include "fixture.h"
#include <array>
#include <memory>

namespace fixture::player
{
struct Point
{
    float x;
    float y;
    float z;
};

struct Rotation
{
    float w;
    float x;
    float y;
    float z;
};

struct Camera;

struct StateId
{
    std::uint32_t value;

    std::uint32_t underlying() const
    {
        return value;
    }
};

struct State
{
    Camera* camera;
    StateId id;
    Rotation rotation{0.5F, -0.5F, 0.5F, -0.5F};

    void GetTranslation(Point& result) const
    {
        result = {1, 2, 3};
    }

    void GetRotation(Rotation& result) const
    {
        result = rotation;
    }
};

struct Camera
{
    static inline Camera* instance = nullptr;
    std::array<std::shared_ptr<State>, 13> states{};
    std::shared_ptr<State> current;
    bool hasPosition = true;

    static Camera* GetSingleton()
    {
        return instance;
    }

    auto GetCameraCurrentState() const
    {
        return current;
    }

    auto GetState(std::uint32_t index) const
    {
        return states.at(index);
    }

    bool QCameraEquals(std::uint32_t index) const
    {
        return current && current == GetState(index);
    }

    bool GetCameraPosition(Point& result, bool addPlayer) const
    {
        result = {addPlayer ? 5.5F : 0.0F, 0, 0};
        return hasPosition;
    }
};

struct Handle
{
    std::uint32_t value;

    explicit operator bool() const
    {
        return value != 0;
    }

    std::uint32_t get_handle() const
    {
        return value;
    }
};

struct Player
{
    static inline Player* instance = nullptr;
    static inline Handle handle{0};

    static Player* GetSingleton()
    {
        return instance;
    }

    static Handle GetPlayerHandle()
    {
        return handle;
    }

    int GetDifficultyLevel() const
    {
        return 6;
    }

    bool IsGodMode() const
    {
        return false;
    }

    bool IsImmortal() const
    {
        return true;
    }
};

struct WorldCamera
{
    struct Frustum
    {
        float near;
        float far;
        bool ortho;
    };

    Frustum viewFrustum{1.25F, 4096, false};

    Point GetWorldTranslate() const
    {
        return {5, 6, 7};
    }
};

struct Main
{
    static inline WorldCamera* root = nullptr;

    static WorldCamera* WorldRootCamera()
    {
        return root;
    }
};

struct Engine
{
    using Camera = player::Camera;
    using State = std::uint32_t;
    using Player = player::Player;
    using Main = player::Main;
    using Point = player::Point;
    using Rotation = player::Rotation;

    static constexpr int StateCount = 13;
    static inline bool ready = true;

    static void RequireWorld(std::uint64_t session = 0)
    {
        if (!ready || (session != 0 && session != 42))
        {
            throw std::runtime_error("World unavailable or session expired.");
        }
    }
};
}
