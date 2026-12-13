#pragma once

#include "../forms/routes.h"
#include "../threading/game_thread.h"
#include "components.h"
#include <memory>
#include <stdexcept>
#include <utility>

namespace f4forge::game
{
class Routes final
{
public:
    explicit Routes(Channel& channel) : registrations_(channel) {}

    template<class Handler>
    void Add(std::string name, Handler handler)
    {
        registrations_.Add(std::move(name), [handler](const DataValue& arguments) -> DataValue {
            // State queries must also work before there is a loaded world.
            if (!threading::IsGameThread())
            {
                throw std::runtime_error("This operation requires the game thread.");
            }
            return handler(arguments);
        });
    }

private:
    forms::RouteSet registrations_;
};

template<void (*Register)(Routes&)>
Component MakeComponent(std::string name)
{
    // Each registration function owns a separate set of routes.
    static std::unique_ptr<Routes> active;
    return {
        std::move(name),
        [](Channel& channel, const std::filesystem::path&) {
            auto routes = std::make_unique<Routes>(channel);
            Register(*routes);
            active = std::move(routes);
        },
        [] {
            active.reset();
        }
    };
}
}
