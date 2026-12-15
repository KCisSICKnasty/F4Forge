#pragma once

#include "../forms/service.h"

namespace f4forge::player {

inline void RegisterPlayer(RouteSet& routes, forms::Session& session, std::function<DataValue()> describe)
{
    routes.Add("forms.player", [&session, describe = std::move(describe)](const DataValue&) {
        const auto generation = session.Require();
        auto result = describe();
        if (!result.is_null()) {
            result["session"] = generation;
        }
        return result;
    });
}

}
