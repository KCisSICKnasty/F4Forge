#include "combat_routes.h"
#include "../diagnostics/store.h"
#include "../forms/engine.h"
#include "components.h"
#include <F4SE/Version.h>
#include <RE/A/ACTOR_LIFE_STATE.h>
#include <RE/T/TaskQueueInterface.h>
#include <REL/ID.h>
#include <cstring>

namespace f4forge::actors::combat {
namespace {

template<std::size_t Size>
void VerifyCode(std::uintptr_t address, const std::uint8_t (&expected)[Size])
{
    diagnostics::CheckCode(address);
    diagnostics::CheckReadable(address, Size);
    if (std::memcmp(reinterpret_cast<const void*>(address), expected, Size) != 0) {
        throw std::runtime_error("Unexpected actor death dispatch code.");
    }
}

using DeathRequest = void (*)(RE::Actor*, RE::Actor*, float, bool, bool);

DeathRequest ResolveDeathRequest()
{
    if (REX::FModule::GetExecutingModule().GetFileVersion() != F4SE::RUNTIME_1_11_240) {
        throw std::runtime_error("NPC death requests are verified only for Fallout 4 1.11.240.");
    }

    // Actor::Kill is absent from CommonLibF4. Verify the pending-job check,
    // myKiller store, arguments to the queue and worker dispatch to slot 0x117.
    const auto entry = REL::ID(2229715).address();
    constexpr std::uint8_t check[] = {
        0x48, 0x89, 0x5C, 0x24, 0x10, 0x48, 0x89, 0x74, 0x24, 0x18, 0x57,
        0x48, 0x83, 0xEC, 0x40, 0x48, 0x8B, 0xF9, 0x0F, 0x29, 0x74, 0x24, 0x30,
        0x48, 0x8B, 0x89, 0x00, 0x03, 0x00, 0x00, 0x41, 0x0F, 0xB6, 0xF1,
        0x0F, 0x28, 0xF2, 0x48, 0x8B, 0xDA, 0x48, 0x85, 0xC9, 0x74, 0x0D,
        0xE8, 0x0E, 0xA4, 0x0D, 0x00, 0x84, 0xC0
    };
    constexpr std::uint8_t enqueue[] = {
        0x89, 0x87, 0x84, 0x03, 0x00, 0x00, 0x45, 0x33, 0xC9, 0x0F, 0xB6,
        0x44, 0x24, 0x70, 0x0F, 0x28, 0xD6, 0x48, 0x8B, 0x0D, 0x9A, 0xDF,
        0x69, 0x02, 0x48, 0x8B, 0xD7, 0x88, 0x44, 0x24, 0x28, 0x40, 0x88,
        0x74, 0x24, 0x20, 0xE8, 0x41, 0x4B, 0xFE, 0xFF
    };
    constexpr std::uint8_t dispatch[] = {0x41, 0xFF, 0x90, 0xB8, 0x08, 0x00, 0x00};
    VerifyCode(entry, check);
    VerifyCode(entry + 0x56, enqueue);
    VerifyCode(REL::ID(2229323).address() + 0x709, dispatch);
    return reinterpret_cast<DeathRequest>(entry);
}

struct Engine {
    using Actor = RE::Actor;
    using ActorRef = RE::NiPointer<Actor>;
    using LifeState = RE::ACTOR_LIFE_STATE;
    using AttackType = RE::POWER_ATTACK_TYPE;

    static ActorRef RequireActor(std::uint32_t id)
    {
        ActorRef actor(RE::TESForm::GetFormByID<Actor>(id));
        if (!actor || actor->IsDeleted()) {
            throw std::invalid_argument("The actor is missing or deleted.");
        }
        auto* base = actor->GetObjectReference();
        if (!base || base->IsDeleted() || base->GetFormType() != RE::ENUM_FORM_ID::kNPC_) {
            throw std::runtime_error("The actor has no valid NPC base definition.");
        }
        return actor;
    }

    static bool IsDeathQueued(const Actor& actor)
    {
        const auto* process = actor.currentProcess;
        return process && process->middleHigh && process->middleHigh->killQueued;
    }

    static void RequireActive(Actor& actor)
    {
        const auto* process = actor.currentProcess;
        if (!process || !process->middleHigh || !process->high || actor.IsDead(false) || IsDeathQueued(actor)) {
            throw std::runtime_error("A living actor with an active high process is required.");
        }
        spatial::RequireLoaded3D(actor);
    }

    static void RequireNpc(Actor& actor)
    {
        const auto* player = RE::PlayerCharacter::GetSingleton();
        if (!player || &actor == player || actor.boolFlags.any(Actor::BOOL_FLAGS::kIsInKillMove)) {
            throw std::runtime_error("Expected an NPC outside a kill move.");
        }
        const auto* process = actor.currentProcess;
        const auto* data = process ? process->middleHigh : nullptr;
        if (!data || data->killQueued || data->scriptDeferredKill || data->deferredKill != 0) {
            throw std::runtime_error("Expected an NPC process without a pending death.");
        }
    }

    static bool CanDie(Actor& actor)
    {
        using Flags = Actor::BOOL_FLAGS;
        const auto* base = actor.GetNPC();
        return !actor.boolFlags.any(Flags::kEssential, Flags::kProtected) &&
            !base->IsEssential() && !base->IsProtected() && !base->IsInvulnerable() &&
            !actor.currentProcess->middleHigh->doNoDamage && !actor.GetGhost() &&
            RE::TaskQueueInterface::GetSingleton() != nullptr;
    }

    static float Health(Actor& actor)
    {
        const auto* values = RE::ActorValue::GetSingleton();
        if (!values || !values->health) {
            throw std::runtime_error("The health actor value is unavailable.");
        }
        return actor.GetActorValue(*values->health);
    }

    static void RequestDeath(Actor& actor, Actor* attacker, float damage, bool sendEvent, bool ragdollInstant)
    {
        const auto request = ResolveDeathRequest();
        request(&actor, attacker, damage, sendEvent, ragdollInstant);
    }
};

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.combat",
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
