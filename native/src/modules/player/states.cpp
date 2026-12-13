#include "engine.h"
#include "state_routes.h"
#include <RE/T/ThirdPersonState.h>

namespace f4forge::player
{
namespace
{
struct StateEngine : Engine
{
    using Third = RE::ThirdPersonState;
    using LookInput = RE::NiPoint2;

    static bool IsThirdPerson(RE::TESCameraState* state)
    {
        return RE::fallout_cast<Third*>(state) != nullptr;
    }
};

const ComponentRegistration states(game::MakeComponent<RegisterStateRoutes<StateEngine>>("player.camera.states"));
}
}
