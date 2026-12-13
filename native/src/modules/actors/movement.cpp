#include "movement_routes.h"
#include "../diagnostics/store.h"
#include "../forms/engine.h"
#include "components.h"
#include <F4SE/Version.h>
#include <RE/B/bhkCharacterController.h>
#include <REL/ID.h>
#include <cstring>

namespace f4forge::actors::movement {
namespace {

template<std::size_t Size>
bool MatchesCode(std::uintptr_t address, const std::uint8_t (&expected)[Size])
{
    diagnostics::CheckCode(address);
    diagnostics::CheckReadable(address, Size);
    return std::memcmp(reinterpret_cast<const void*>(address), expected, Size) == 0;
}

enum class AvoidanceDispatch {
    NoEffect,
    Dispatched
};

struct Engine {
    using Actor = RE::Actor;
    using ActorRef = RE::NiPointer<Actor>;
    using Point = RE::NiPoint3;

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

    static RE::NiPointer<RE::bhkCharacterController> Controller(Actor& actor)
    {
        const auto* process = actor.currentProcess;
        if (!process || !process->middleHigh) {
            return nullptr;
        }
        return process->middleHigh->charController;
    }

    static std::uint32_t ReadFilter(RE::bhkCharacterController& controller)
    {
        if (REX::FModule::GetExecutingModule().GetFileVersion() != F4SE::RUNTIME_1_11_240) {
            throw std::runtime_error("Collision filter access is verified only for Fallout 4 1.11.240.");
        }

        // Despite the Actor declaration, GetCurrentCollisionGroup passes a
        // collision object in RCX and a caller-owned CFilter in RDX.
        constexpr std::uint8_t caller[] = {
            0x48, 0x8B, 0xC8, 0xE8, 0x69, 0x00, 0xC0, 0x00, 0x8B, 0x18,
            0x48, 0x8B, 0x4C, 0x24, 0x48, 0xC1, 0xEB, 0x10
        };
        constexpr std::uint8_t reader[] = {
            0x48, 0x89, 0x5C, 0x24, 0x20, 0x41, 0x56, 0x48, 0x83, 0xEC, 0x20, 0x48,
            0x8B, 0xD9, 0x4C, 0x8B, 0xF2, 0x48, 0x8B, 0x49, 0x20, 0x48, 0x85, 0xC9
        };
        const auto entry = RE::ID::Actor::GetCollisionFilter.address();
        const auto call = RE::ID::Actor::GetCurrentCollisionGroup.address() + 0x5F;
        if (!MatchesCode(call, caller) || !MatchesCode(entry, reader)) {
            throw std::runtime_error("Unexpected character controller collision filter ABI.");
        }

        using Read = RE::CFilter* (*)(RE::bhkNPCollisionObject*, RE::CFilter*);
        const auto read = reinterpret_cast<Read>(entry);
        RE::CFilter result{};
        if (read(&controller, &result) != &result) {
            throw std::runtime_error("The collision filter reader returned an unexpected buffer.");
        }
        return result.filter;
    }

    static void RequireActive(Actor& actor)
    {
        const auto* process = actor.currentProcess;
        const auto* cell = actor.GetParentCell();
        if (!process || !process->high || !process->middleHigh || !cell || !cell->IsAttached() ||
            actor.IsDead(false) || process->middleHigh->killQueued || actor.IsDisabled()) {
            throw std::runtime_error("Expected a living, active actor in an attached cell.");
        }
        spatial::RequireLoaded3D(actor);
    }

    static void RequireNpc(Actor& actor)
    {
        const auto* player = RE::PlayerCharacter::GetSingleton();
        if (!player || &actor == player) {
            throw std::invalid_argument("This update requires an NPC.");
        }
    }

    static RE::NiPointer<RE::NiAVObject> Root(Actor& actor)
    {
        return RE::NiPointer<RE::NiAVObject>(actor.Get3D());
    }

    static RE::NiPointer<RE::NiAVObject> LoadedScene(Actor& actor)
    {
        // Bone lookup uses the reference's loaded scene, even in first person.
        if (!actor.loadedData) {
            return nullptr;
        }
        return actor.loadedData->data3D;
    }

    static DataValue MotionState(Actor& actor)
    {
        RequireActive(actor);
        const auto& data = *actor.currentProcess->high;
        return {{"allowRotation", data.lastGraphAllowRotation}, {"graphDriven", data.lastGraphDriven}};
    }

    static void RequireMovementController(Actor& actor)
    {
        if (!actor.movementController) {
            throw std::runtime_error("A movement controller is required.");
        }
    }

    static AvoidanceDispatch AvoidanceResult(Actor& actor)
    {
        // The stock NPC and player share an empty virtual. Other overrides
        // provide no readback, so report only that the call was dispatched.
        if (REX::FModule::GetExecutingModule().GetFileVersion() == F4SE::RUNTIME_1_11_240) {
            std::uintptr_t table = 0;
            std::memcpy(&table, &actor, sizeof(table));
            const auto method = diagnostics::CheckVtableSlot(table, 0xC8);
            constexpr std::uint8_t empty[] = {0xC2, 0x00, 0x00};
            if (method == REL::ID(2718265).address() && MatchesCode(method, empty)) {
                return AvoidanceDispatch::NoEffect;
            }
        }
        return AvoidanceDispatch::Dispatched;
    }
};

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.movement",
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
