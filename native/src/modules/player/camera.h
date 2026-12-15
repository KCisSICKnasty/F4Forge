#pragma once

#include "../forms/arguments.h"

#include "../game/routes.h"
#include <cmath>

namespace f4forge::player
{
template<class Engine>
auto& RequirePlayer()
{
    Engine::RequireWorld();
    auto* player = Engine::Player::GetSingleton();
    if (!player)
    {
        throw std::runtime_error("The player is unavailable.");
    }
    return *player;
}

template<class Engine>
auto& RequireCamera()
{
    Engine::RequireWorld();
    auto* camera = Engine::Camera::GetSingleton();
    if (!camera)
    {
        throw std::runtime_error("The player camera is unavailable.");
    }
    return *camera;
}

template<class Engine>
auto ReadState(const DataValue& input)
{
    // GetState indexes a fixed array without checking the caller's index.
    const auto id = forms::ReadUnsigned(input.at("state"), "state", Engine::StateCount - 1);
    return static_cast<typename Engine::State>(id);
}

template<class Engine, class Pointer>
DataValue StateId(const Pointer& state)
{
    if (!state)
    {
        return nullptr;
    }
    const auto id = state->id.underlying();
    if (id >= static_cast<std::uint32_t>(Engine::StateCount))
    {
        throw std::runtime_error("The camera returned an unknown state.");
    }
    return id;
}

template<class Engine>
auto RequireCurrent(typename Engine::Camera& camera)
{
    auto current = camera.GetCameraCurrentState();
    if (!current || current->camera != &camera)
    {
        throw std::runtime_error("The player camera has no active state.");
    }
    return current;
}

inline float CheckedComponent(float value)
{
    if (!std::isfinite(value))
    {
        throw std::runtime_error("The camera returned a non-finite component.");
    }
    return value;
}

template<class Point>
DataValue CopyPosition(const Point& point)
{
    return {{"x", CheckedComponent(point.x)}, {"y", CheckedComponent(point.y)}, {"z", CheckedComponent(point.z)}};
}
}
