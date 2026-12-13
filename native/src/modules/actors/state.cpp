#include "state_routes.h"
#include "../forms/engine.h"
#include "components.h"

namespace f4forge::actors {
namespace {

RE::NiPointer<RE::Actor> ResolveActor(std::uint32_t id)
{
    RE::NiPointer<RE::Actor> actor(RE::TESForm::GetFormByID<RE::Actor>(id));
    if (!actor || actor->IsDeleted()) {
        return nullptr;
    }

    // CommonLib's GetNPC dereferences the base before asserting its form type.
    auto* base = actor->GetObjectReference();
    if (base == nullptr || base->GetFormType() != RE::ENUM_FORM_ID::kNPC_ || base->IsDeleted()) {
        throw std::runtime_error("The actor has no valid NPC base definition.");
    }
    return actor;
}

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.state",
    [](Channel& channel, const std::filesystem::path&) {
        auto routes = std::make_unique<forms::RouteSet>(channel);
        RegisterStateRoutes<RE::Actor>(*routes, forms::World(), ResolveActor, forms::Describe);
        ActiveRoutes() = std::move(routes);
    },
    [] {
        ActiveRoutes().reset();
    }
});

}
}
