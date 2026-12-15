#pragma once

#include "../forms/arguments.h"

#include "routes.h"

namespace f4forge::game::state
{
template<class Main, class Player, class PositionEvent>
void Register(Routes& routes)
{
    routes.Add("game.state.is_data_loaded", [](const DataValue&) {
        return Main::QGameDataLoaded();
    });
    routes.Add("game.state.should_systems_update", [](const DataValue&) {
        return Main::QGameSystemsShouldUpdate();
    });
    routes.Add("game.state.process_player_position", [](const DataValue& input) {
        const auto phase = forms::ReadUnsigned(input.at("phase"), "phase", PositionEvent::kFinishPositionPlayer);
        const auto noLoadScreen = input.at("noLoadScreen").get<bool>();
        if (!Main::QGameDataLoaded())
        {
            throw std::runtime_error("Game data is unavailable.");
        }
        auto* main = Main::GetSingleton();
        auto* player = Player::GetSingleton();
        if (!main || !player)
        {
            throw std::runtime_error("The main event sink or player event source is unavailable.");
        }

        // The player owns the event source. Only invoke Main, never broadcast a synthetic event.
        const PositionEvent event{static_cast<typename PositionEvent::EVENT_TYPE>(phase), noLoadScreen};
        return main->ProcessEvent(event, player);
    });
}
}
