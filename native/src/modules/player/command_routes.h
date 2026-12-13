#pragma once

#include "camera.h"
#include "../actors/spatial_values.h"

namespace f4forge::player
{
template<class Engine>
auto RequireSlot(typename Engine::Camera& camera, typename Engine::State id)
{
    auto slot = camera.GetState(id);
    if (!slot || slot->camera != &camera || slot->id.underlying() != static_cast<std::uint32_t>(id))
    {
        throw std::runtime_error("The requested player camera state is unavailable.");
    }
    return slot;
}

template<class Engine>
std::uint32_t TargetId(const DataValue& input)
{
    Engine::RequireWorld(forms::RequiredSession(input, "session"));
    return forms::RequiredFormId(input, "formId");
}

template<class Engine>
void RegisterCommands(game::Routes& routes)
{
    routes.Add("player.initiate_spectator", [](const DataValue& input) {
        const auto target = Engine::RequireActor(TargetId<Engine>(input));
        RequirePlayer<Engine>().InitiateSpectator(target.get());
        return true;
    });
    routes.Add("player.show_first_person", [](const DataValue& input) {
        const auto show = input.at("show").get<bool>();
        Engine::RequireWorld();
        auto* queue = Engine::Queue::GetSingleton();
        if (!queue)
        {
            throw std::runtime_error("The engine task queue is unavailable.");
        }
        // This is the requested engine action, already running on the game thread.
        queue->QueueShow1stPerson(show);
        return true;
    });
    routes.Add("player.camera.set_fov", [](const DataValue& input) {
        const auto degrees = actors::spatial::ReadNumber(input, "degrees");
        if (degrees <= 0 || degrees >= 180)
        {
            throw std::invalid_argument("Camera FOV must be between 0 and 180 degrees, exclusive.");
        }
        Engine::RequireWorld();
        auto* main = Engine::Main::GetSingleton();
        if (!main || !Engine::Main::WorldRootCamera())
        {
            throw std::runtime_error("The main world camera is unavailable.");
        }
        main->SetCameraFOV(degrees);
        return true;
    });
    routes.Add("player.camera.set_enabled", [](const DataValue& input) {
        const auto enabled = input.at("enabled").get<bool>();
        RequireCamera<Engine>().SetEnabled(enabled);
        return true;
    });
    routes.Add("player.camera.set_root", [](const DataValue& input) {
        const auto root = Engine::RequireRoot(TargetId<Engine>(input));
        RequireCamera<Engine>().SetCameraRoot(root.get());
        return true;
    });
    routes.Add("player.camera.update", [](const DataValue&) {
        auto& camera = RequireCamera<Engine>();
        if (!camera.cameraRoot || !camera.GetCameraCurrentState())
        {
            throw std::runtime_error("Updating requires a camera root and an active state.");
        }
        camera.Update();
        return true;
    });
    routes.Add("player.camera.push_state", [](const DataValue& input) {
        const auto id = ReadState<Engine>(input);
        auto& camera = RequireCamera<Engine>();
        const auto slot = RequireSlot<Engine>(camera, id);
        const auto current = RequireCurrent<Engine>(camera);
        return StateId<Engine>(camera.PushState(id));
    });
    routes.Add("player.camera.pop_state", [](const DataValue&) -> DataValue {
        auto& camera = RequireCamera<Engine>();
        if (camera.tempReturnStates.empty())
        {
            return nullptr;
        }
        // Hold both candidates while copying the raw return value from the engine.
        const auto previous = camera.tempReturnStates.back();
        const auto current = RequireCurrent<Engine>(camera);
        if (!previous || previous->camera != &camera)
        {
            throw std::runtime_error("Invalid camera return state.");
        }
        return StateId<Engine>(camera.PopState());
    });
    routes.Add("player.camera.set_state", [](const DataValue& input) {
        const auto id = ReadState<Engine>(input);
        auto& camera = RequireCamera<Engine>();
        const auto state = RequireSlot<Engine>(camera, id);
        camera.SetState(state.get());
        return true;
    });
    routes.Add("player.camera.start_furniture", [](const DataValue& input) {
        const auto furniture = Engine::RequireFurniture(TargetId<Engine>(input));
        RequireCamera<Engine>().StartFurnitureMode(furniture.get());
        return true;
    });
    routes.Add("player.camera.start_pipboy", [](const DataValue& input) {
        const auto force = input.at("force").get<bool>();
        RequireCamera<Engine>().StartPipboyMode(force);
        return true;
    });
    routes.Add("player.camera.stop_pipboy", [](const DataValue&) {
        RequireCamera<Engine>().StopPipboyMode();
        return true;
    });
    routes.Add("player.camera.toggle_free", [](const DataValue& input) {
        const auto freeze = input.at("freezeTime").get<bool>();
        RequireCamera<Engine>().ToggleFreeCameraMode(freeze);
        return true;
    });
}
}
