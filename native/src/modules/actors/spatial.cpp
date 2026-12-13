#include "spatial_routes.h"
#include "../forms/engine.h"
#include "components.h"

namespace f4forge::actors::spatial {
namespace {

struct Engine {
    using Actor = RE::Actor;
    using Point = RE::NiPoint3;
    using Location = RE::ACTOR_LOS_LOCATION;
    using UpdateFlag = RE::RESET_3D_FLAGS;
    using Handle = RE::ActorHandle;

    static RE::NiPointer<Actor> Resolve(std::uint32_t id)
    {
        RE::NiPointer<Actor> actor(RE::TESForm::GetFormByID<Actor>(id));
        if (!actor || actor->IsDeleted()) {
            return nullptr;
        }
        auto* base = actor->GetObjectReference();
        if (base == nullptr || base->IsDeleted() || base->GetFormType() != RE::ENUM_FORM_ID::kNPC_) {
            throw std::runtime_error("The actor has no valid NPC base definition.");
        }
        return actor;
    }

    static Handle GetHandle(Actor* actor)
    {
        return RE::BSPointerHandleManagerInterface<Actor>::GetHandle(actor);
    }

    static DataValue Describe(RE::TESForm* form)
    {
        return forms::Describe(form);
    }
};

static_assert(std::to_underlying(Engine::Location::kFeet) == 4);
static_assert(std::to_underlying(Engine::UpdateFlag::kDismemberment) == (1 << 11));

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.spatial",
    [](Channel& channel, const std::filesystem::path&) {
        auto routes = std::make_unique<forms::RouteSet>(channel);
        RegisterRoutes<Engine>(*routes, forms::World());
        ActiveRoutes() = std::move(routes);
    },
    [] {
        ActiveRoutes().reset();
    }
});

}
}
