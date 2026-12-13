#pragma once

#include "../forms/engine.h"

namespace f4forge::player
{
struct Engine
{
    using Camera = RE::PlayerCamera;
    using State = RE::CameraState;
    using Player = RE::PlayerCharacter;
    using Main = RE::Main;
    using Point = RE::NiPoint3;
    using Rotation = RE::NiQuaternion;

    static constexpr auto StateCount = RE::CameraStates::kTotal;

    static void RequireWorld(std::uint64_t session = 0)
    {
        forms::World().Require(session);
    }
};
}
