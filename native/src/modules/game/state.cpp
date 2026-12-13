#include "state_routes.h"
#include <RE/M/Main.h>
#include <RE/P/PlayerCharacter.h>
#include <RE/P/PositionPlayerEvent.h>

namespace f4forge::game::state
{
const ComponentRegistration component(
    MakeComponent<Register<RE::Main, RE::PlayerCharacter, RE::PositionPlayerEvent>>("game.state"));
}
