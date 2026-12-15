#include "route_set.h"
#include "../extensions/transport.h"
#include "components.h"
#include <Windows.h>

namespace f4forge::game_data
{
namespace
{
std::unique_ptr<RouteSet> routes;

void Start(Channel& owner, const std::filesystem::path&)
{
    routes = std::make_unique<RouteSet>(owner);
    routes->Add("runtime.native_plugin_loaded", [](const DataValue& request) -> DataValue {
        const auto name = request.at("name").get<std::string>();
        if (name.empty() || name.find('\0') != std::string::npos || name.find_first_of("/\\:") != std::string::npos)
        {
            throw std::invalid_argument("Expected a native plugin filename.");
        }
        const std::u8string utf8Name(name.begin(), name.end());
        return GetModuleHandleW(std::filesystem::path(utf8Name).c_str()) != nullptr;
    });
    routes->Add("runtime.data_ready", [](const DataValue&) -> DataValue {
        return game_events::Host().DataReady();
    });
}

void Stop()
{
    routes.reset();
}

const ComponentRegistration component({"game.data.extensions", Start, Stop});
} // namespace
} // namespace f4forge::game_data
