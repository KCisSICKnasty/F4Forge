#pragma once

#include "command_routes.h"

namespace f4forge::player
{
template<class Engine>
auto ExpectedState(const DataValue& input)
{
    const auto id = ReadState<Engine>(input);
    auto& camera = RequireCamera<Engine>();
    const auto current = RequireCurrent<Engine>(camera);
    if (current->id.underlying() != static_cast<std::uint32_t>(id))
    {
        throw std::runtime_error("The active camera state changed.");
    }
    return current;
}

template<class Engine>
auto ThirdPerson(bool requireActive)
{
    using Third = typename Engine::Third;
    auto& camera = RequireCamera<Engine>();
    const auto slot = RequireSlot<Engine>(camera, Third::STATE);
    // CommonLib's typed GetState uses a static cast. Check RTTI before that cast.
    if (!Engine::IsThirdPerson(slot.get()))
    {
        throw std::runtime_error("The third-person slot has an unexpected state type.");
    }
    if (requireActive && camera.GetCameraCurrentState().get() != slot.get())
    {
        throw std::runtime_error("The third-person camera must be active.");
    }
    return camera.template GetState<Third>();
}

template<class Engine>
void RegisterStateRoutes(game::Routes& routes)
{
    routes.Add("player.camera.begin_state", [](const DataValue& input) {
        ExpectedState<Engine>(input)->Begin();
        return true;
    });
    routes.Add("player.camera.end_state", [](const DataValue& input) {
        ExpectedState<Engine>(input)->End();
        return true;
    });
    routes.Add("player.camera.update_state", [](const DataValue& input) {
        auto current = ExpectedState<Engine>(input);
        // The state proposes the next state. Applying it is a separate camera operation.
        decltype(current) next{};
        current->Update(next);
        return StateId<Engine>(next);
    });
    routes.Add("player.camera.get_free_rotation", [](const DataValue&) {
        return ThirdPerson<Engine>(false)->GetFreeRotationMode();
    });
    routes.Add("player.camera.set_free_rotation", [](const DataValue& input) {
        const auto enabled = input.at("enabled").get<bool>();
        const auto modify = input.at("modifyRotation").get<bool>();
        ThirdPerson<Engine>(true)->SetFreeRotationMode(enabled, modify);
        return true;
    });
    routes.Add("player.camera.handle_look_input", [](const DataValue& input) {
        const auto x = actors::spatial::ReadNumber(input, "x");
        const auto y = actors::spatial::ReadNumber(input, "y");
        const typename Engine::LookInput look{x, y};
        ThirdPerson<Engine>(true)->HandleLookInput(look);
        return true;
    });
    routes.Add("player.camera.process_weapon_drawn_change", [](const DataValue& input) {
        const auto drawn = input.at("drawn").get<bool>();
        ThirdPerson<Engine>(true)->ProcessWeaponDrawnChange(drawn);
        return true;
    });
    routes.Add("player.camera.update_rotation", [](const DataValue&) {
        ThirdPerson<Engine>(true)->UpdateRotation();
        return true;
    });
}
}
