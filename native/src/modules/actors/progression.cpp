#include "progression_routes.h"
#include "perk_entries.h"
#include "../forms/engine.h"
#include "components.h"

namespace f4forge::actors::progression {
namespace {

template<class T>
T* RequireForm(std::uint32_t id, const char* description)
{
    auto* form = RE::TESForm::GetFormByID<T>(id);
    if (form == nullptr || form->IsDeleted()) {
        throw std::invalid_argument(std::string("Expected a live ") + description + " form.");
    }
    return form;
}

struct Engine {
    using Actor = RE::Actor;
    using CastReason = RE::MagicSystem::CannotCastReason;

    static RE::NiPointer<Actor> ResolveActor(std::uint32_t id)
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

    static RE::BGSPerk* RequirePerk(std::uint32_t id)
    {
        return RequireForm<RE::BGSPerk>(id, "perk");
    }

    static RE::TESIdleForm* RequireIdle(std::uint32_t id)
    {
        return RequireForm<RE::TESIdleForm>(id, "idle animation");
    }

    static RE::MagicItem* RequireMagicItem(std::uint32_t id)
    {
        return RequireForm<RE::MagicItem>(id, "magic item");
    }

    static RE::ActorValueInfo* RequireValue(std::uint32_t id)
    {
        return RequireForm<RE::ActorValueInfo>(id, "statistic");
    }

    static RE::NiPointer<RE::TESObjectREFR> Reference(std::optional<std::uint32_t> id)
    {
        if (!id) {
            return nullptr;
        }
        return RE::NiPointer<RE::TESObjectREFR>(RequireForm<RE::TESObjectREFR>(*id, "reference"));
    }

    static void UseSkill(Actor& actor, RE::ActorValueInfo* value, float amount, std::optional<std::uint32_t> source)
    {
        if (value->avType != RE::ActorValue::AVType::kSkill) {
            throw std::invalid_argument("UseActorSkill requires a skill actor value.");
        }
        if (!source) {
            actor.UseSkill(value, amount, nullptr);
            return;
        }
        forms::WithForm(*source, [&](RE::TESForm& form) {
            if (form.IsDeleted()) {
                throw std::invalid_argument("The skill source no longer exists.");
            }
            actor.UseSkill(value, amount, &form);
        });
    }

    static void RequireSpecial(const RE::ActorValueInfo& value)
    {
        const auto* values = RE::ActorValue::GetSingleton();
        if (values == nullptr || !value.modifiedCallback) {
            throw std::runtime_error("The SPECIAL change handler is unavailable.");
        }
        if (&value != values->strength && &value != values->perception && &value != values->endurance &&
            &value != values->charisma && &value != values->intelligence && &value != values->agility &&
            &value != values->luck) {
            throw std::invalid_argument("Expected a SPECIAL attribute.");
        }
    }

    static DataValue ReadEntries(Actor& actor, std::uint8_t entryPoint, std::uint64_t generation)
    {
        return ReadPerkEntries(actor, entryPoint, generation);
    }
};

static_assert(std::to_underlying(RE::BGSEntryPoint::ENTRY_POINT::kSetFatigueToAPMult) == 0x9D);

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.progression",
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
