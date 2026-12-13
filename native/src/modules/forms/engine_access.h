#pragma once

#include "../threading/game_thread.h"
#include <stdexcept>

namespace f4forge::forms {

// Native load callbacks can run while the managed world session is unavailable.
inline void RequireEngineThread()
{
    if (!threading::IsGameThread()) {
        throw std::runtime_error("This operation requires the game thread.");
    }
}

}
