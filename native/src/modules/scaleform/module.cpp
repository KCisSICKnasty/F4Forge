#include "route_set.h"
#include "../extensions/transport.h"
#include "components.h"
#include "conversion.h"
#include <Scaleform/G/GFx_ASMovieRootBase.h>

namespace f4forge::scaleform
{
namespace
{
using Value = Scaleform::GFx::Value;
std::unique_ptr<RouteSet> routes;

Scaleform::Ptr<Scaleform::GFx::Movie> Movie(const DataValue& request)
{
    extensions::RequireGameThread();
    const auto* ui = RE::UI::GetSingleton();
    const auto menu = ui != nullptr ? ui->GetMenu(RE::BSFixedString(request.at("menu").get<std::string>())) : nullptr;
    if (!menu || !menu->OnStack() || !menu->uiMovie)
    {
        throw std::runtime_error("The requested Scaleform menu is not open.");
    }
    return menu->uiMovie;
}

void Start(Channel& owner, const std::filesystem::path&)
{
    routes = std::make_unique<RouteSet>(owner);
    routes->Add("ui.movie.read", [](const DataValue& request) -> DataValue {
        const auto movie = Movie(request);
        Value result;
        if (!movie->GetVariable(&result, request.at("path").get<std::string>().c_str()))
        {
            throw std::invalid_argument("Scaleform variable was not found.");
        }
        ConversionBudget budget;
        return Read(result, budget);
    });
    routes->Add("ui.movie.write", [](const DataValue& request) -> DataValue {
        const auto movie = Movie(request);
        ConversionBudget budget;
        const auto value = Write<Value>(*movie, request.at("value"), budget);
        if (!movie->SetVariable(request.at("path").get<std::string>().c_str(), value))
        {
            throw std::runtime_error("Scaleform variable write failed.");
        }
        return true;
    });
    routes->Add("ui.movie.invoke", [](const DataValue& request) -> DataValue {
        const auto movie = Movie(request);
        ConversionBudget budget;
        const auto arguments = WriteArguments<Value>(*movie, request.at("arguments"), budget);
        Value result;
        if (!movie->Invoke(request.at("path").get<std::string>().c_str(), &result, arguments.data(),
                           static_cast<std::uint32_t>(arguments.size())))
        {
            throw std::runtime_error("Scaleform function invocation failed.");
        }
        return request.value("discardResult", false) ? DataValue(true) : Read(result, budget);
    });
}

void Stop()
{
    routes.reset();
}

const ComponentRegistration component({"ui.scaleform", Start, Stop});
} // namespace
} // namespace f4forge::scaleform
