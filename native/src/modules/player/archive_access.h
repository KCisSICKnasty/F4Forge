#pragma once

#include "command_routes.h"

namespace f4forge::player
{
// Loading and reverting may run while the forms session is marked unavailable.
// These calls use only a checked camera slot and the engine's live form buffer.
template<class Engine>
struct ArchiveAccess
{
    using State = typename Engine::State;

    static auto Resolve(State id)
    {
        if (!threading::IsGameThread())
        {
            throw std::runtime_error("This operation requires the game thread.");
        }
        if (static_cast<std::uint32_t>(id) >= static_cast<std::uint32_t>(Engine::StateCount))
        {
            throw std::invalid_argument("Invalid camera state for serialization.");
        }
        auto* camera = Engine::Camera::GetSingleton();
        if (!camera)
        {
            throw std::runtime_error("The player camera is unavailable.");
        }
        return RequireSlot<Engine>(*camera, id);
    }

    static void Save(State id, typename Engine::SaveBuffer& buffer)
    {
        Resolve(id)->SaveGame(&buffer);
    }

    static void Load(State id, typename Engine::LoadBuffer& buffer)
    {
        Resolve(id)->LoadGame(&buffer);
    }

    static void Revert(State id, typename Engine::LoadBuffer& buffer)
    {
        Resolve(id)->Revert(&buffer);
    }
};
}
