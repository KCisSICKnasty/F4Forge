#include "file_lookup.h"
#include "form_routes.h"
#include <cmath>

namespace f4forge::forms {
namespace {

RE::TESForm* Resolve(const DataValue& request)
{
    World().Require();
    if (request.at("plugin").get_ref<const std::string&>().empty()) {
        return RE::TESForm::GetFormByID(RequiredFormId(request, "localId"));
    }
    auto* data = RE::TESDataHandler::GetSingleton();
    return data != nullptr ? ResolvePluginForm(*data, request) : nullptr;
}

const FormComponent component("forms.game_data", [](RouteSet& routes) {
    routes.Add("forms.plugin_active", [](const DataValue& request) -> DataValue {
        World().Require();
        const auto name = GameFileName(request, "name");
        auto* data = RE::TESDataHandler::GetSingleton();
        return data != nullptr &&
               (data->LookupLoadedModByName(name) != nullptr || data->LookupLoadedLightModByName(name) != nullptr);
    });
    routes.Add("forms.description", [](const DataValue& request) -> DataValue {
        auto* form = Resolve(request);
        auto* description = form != nullptr ? form->As<RE::TESDescription>() : nullptr;
        if (description == nullptr)
        {
            return "";
        }
        RE::BSString text;
        description->GetDescription(text, form);
        return std::string(text.c_str() != nullptr ? text.c_str() : "");
    });
    routes.Add("forms.global.read", [](const DataValue& request) -> DataValue {
        auto* form = Resolve(request);
        auto* global = form != nullptr ? form->As<RE::TESGlobal>() : nullptr;
        if (global == nullptr)
        {
            throw std::invalid_argument("Global variable was not found.");
        }
        return global->value;
    });
    routes.Add("forms.global.write", [](const DataValue& request) -> DataValue {
        const auto value = request.at("value").get<float>();
        if (!std::isfinite(value))
        {
            throw std::invalid_argument("Global values must be finite.");
        }
        auto* form = Resolve(request);
        auto* global = form != nullptr ? form->As<RE::TESGlobal>() : nullptr;
        if (global == nullptr)
        {
            throw std::invalid_argument("Global variable was not found.");
        }
        global->value = value;
        return true;
    });
});

}
}
