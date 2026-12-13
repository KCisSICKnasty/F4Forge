#pragma once

#include "camera.h"

namespace f4forge::player
{
template<class Engine>
void RegisterQueries(game::Routes& routes)
{
    routes.Add("player.get_difficulty", [](const DataValue&) {
        return RequirePlayer<Engine>().GetDifficultyLevel();
    });
    routes.Add("player.get_handle", [](const DataValue&) -> DataValue {
        Engine::RequireWorld();
        auto handle = Engine::Player::GetPlayerHandle();
        if (!handle)
        {
            return nullptr;
        }
        return handle.get_handle();
    });
    routes.Add("player.is_god_mode", [](const DataValue&) {
        return RequirePlayer<Engine>().IsGodMode();
    });
    routes.Add("player.is_immortal", [](const DataValue&) {
        return RequirePlayer<Engine>().IsImmortal();
    });
    routes.Add("player.camera.get_world_root", [](const DataValue&) -> DataValue {
        Engine::RequireWorld();
        const auto* root = Engine::Main::WorldRootCamera();
        if (!root)
        {
            return nullptr;
        }
        const auto& frustum = root->viewFrustum;
        return {{"position", CopyPosition(root->GetWorldTranslate())},
            {"nearPlane", CheckedComponent(frustum.near)}, {"farPlane", CheckedComponent(frustum.far)},
            {"orthographic", frustum.ortho}};
    });
    routes.Add("player.camera.get_position", [](const DataValue& input) -> DataValue {
        const auto addPlayer = input.at("addPlayerPosition").get<bool>();
        typename Engine::Point position{};
        if (!RequireCamera<Engine>().GetCameraPosition(position, addPlayer))
        {
            return nullptr;
        }
        return CopyPosition(position);
    });
    routes.Add("player.camera.get_current_state", [](const DataValue&) {
        return StateId<Engine>(RequireCamera<Engine>().GetCameraCurrentState());
    });
    routes.Add("player.camera.get_state", [](const DataValue& input) -> DataValue {
        const auto id = ReadState<Engine>(input);
        auto& camera = RequireCamera<Engine>();
        const auto state = camera.GetState(id);
        if (!state)
        {
            return nullptr;
        }
        const auto current = camera.GetCameraCurrentState();
        return {{"state", StateId<Engine>(state)}, {"active", state.get() == current.get()}};
    });
    routes.Add("player.camera.is_state", [](const DataValue& input) {
        const auto id = ReadState<Engine>(input);
        return RequireCamera<Engine>().QCameraEquals(id);
    });
    routes.Add("player.camera.get_translation", [](const DataValue&) {
        const auto state = RequireCurrent<Engine>(RequireCamera<Engine>());
        typename Engine::Point translation{};
        state->GetTranslation(translation);
        return CopyPosition(translation);
    });
    routes.Add("player.camera.get_rotation", [](const DataValue&) {
        const auto state = RequireCurrent<Engine>(RequireCamera<Engine>());
        typename Engine::Rotation rotation{};
        state->GetRotation(rotation);
        auto result = CopyPosition(rotation);
        result["w"] = CheckedComponent(rotation.w);
        return result;
    });
}
}
