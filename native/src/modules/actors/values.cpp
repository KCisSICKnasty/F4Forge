#include "value_routes.h"
#include "../forms/form_routes.h"

namespace f4forge::actors {
namespace {

RE::ActorValueInfo& ActorValue(std::uint32_t id)
{
    auto* value = RE::TESForm::GetFormByID<RE::ActorValueInfo>(id);
    if (value == nullptr) {
        throw std::invalid_argument("The supplied form is not an actor value definition.");
    }
    return *value;
}

RE::Actor& Actor(RE::TESForm& form)
{
    auto* actor = form.As<RE::Actor>();
    if (actor == nullptr) {
        throw std::invalid_argument("The supplied form is not an actor.");
    }
    return *actor;
}

const forms::FormComponent component("actors.values", [](RouteSet& routes) {
    ValueBackend backend;
    backend.actorValue = [](std::uint32_t id, std::uint32_t valueId, ValueKind kind) {
        return forms::WithForm(id, [&](RE::TESForm& form) {
            auto& actor = Actor(form);
            const auto& value = ActorValue(valueId);
            if (kind == ValueKind::Base) {
                return actor.GetBaseActorValue(value);
            }
            if (kind == ValueKind::Permanent) {
                return actor.GetPermanentActorValue(value);
            }
            return actor.GetActorValue(value);
        });
    };
    backend.setBaseValue = [](std::uint32_t id, std::uint32_t valueId, float amount) {
        forms::WithForm(id, [&](RE::TESForm& form) {
            Actor(form).SetBaseActorValue(ActorValue(valueId), amount);
            return true;
        });
    };
    RegisterValues(routes, forms::World(), backend);
});

}
}
