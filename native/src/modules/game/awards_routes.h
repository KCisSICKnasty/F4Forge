#pragma once

#include "../forms/arguments.h"

#include "routes.h"
#include <limits>

namespace f4forge::game::awards
{
inline std::int32_t ReadAwardId(const DataValue& input)
{
    constexpr auto maximum = (std::numeric_limits<std::int32_t>::max)();
    return static_cast<std::int32_t>(forms::ReadUnsigned(input.at("awardId"), "awardId", maximum));
}

template<class Awards>
void Register(Routes& routes)
{
    // The game owns the provider. Resolve it for each request and never run
    // provider lifecycle methods as part of framework startup or shutdown.
    routes.Add("game.awards.is_ultimate_earned", [](const DataValue&) {
        return Awards::GetSingleton().DoGetUltimateAwardEarned();
    });
    routes.Add("game.awards.unlock", [](const DataValue& input) {
        const auto id = ReadAwardId(input);
        Awards::GetSingleton().DoUnlockAward(id);
        return true;
    });
    routes.Add("game.awards.clear", [](const DataValue& input) {
        const auto id = ReadAwardId(input);
        Awards::GetSingleton().DoClearAward(id);
        return true;
    });
    routes.Add("game.awards.initialize", [](const DataValue&) {
        Awards::GetSingleton().DoInitialize();
        return true;
    });
    routes.Add("game.awards.register", [](const DataValue&) {
        Awards::GetSingleton().DoRegister();
        return true;
    });
    routes.Add("game.awards.destroy", [](const DataValue&) {
        Awards::GetSingleton().DoDestroy();
        return true;
    });
}
}
