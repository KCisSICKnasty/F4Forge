#include "dialogue_routes.h"
#include "../forms/engine.h"
#include "components.h"
#include <RE/I/INTERACTING_STATE.h>
#include <RE/P/PTYPE.h>
#include <RE/S/SIT_SLEEP_STATE.h>
#include <mutex>

namespace f4forge::actors::dialogue {
namespace {

template<class T>
T* LiveForm(std::uint32_t id)
{
    auto* form = RE::TESForm::GetFormByID<T>(id);
    if (form == nullptr || form->IsDeleted()) {
        throw std::invalid_argument("The form is missing, deleted or of the wrong type.");
    }
    return form;
}

std::optional<RE::PTYPE> PackageType(RE::ActorPackage& active)
{
    // The package can be replaced by the engine. Only copy the type while locked.
    const std::lock_guard lock(active.packageLock);
    if (active.package == nullptr) {
        return std::nullopt;
    }
    return static_cast<RE::PTYPE>(active.package->data.packType);
}

bool HasDialoguePackage(RE::Actor& actor)
{
    auto& process = *actor.currentProcess;
    return PackageType(process.currentPackage) == RE::PTYPE::kInGameDialogue ||
        PackageType(process.middleHigh->runOncePackage) == RE::PTYPE::kInGameDialogue;
}

struct Engine {
    using Actor = RE::Actor;
    using SoundHandle = RE::BSSoundHandle;
    using Ref = RE::NiPointer<RE::TESObjectREFR>;

    static RE::NiPointer<Actor> RequireActor(std::uint32_t id)
    {
        RE::NiPointer<Actor> actor(LiveForm<Actor>(id));
        auto* base = actor->GetObjectReference();
        if (base == nullptr || base->IsDeleted() || base->GetFormType() != RE::ENUM_FORM_ID::kNPC_) {
            throw std::runtime_error("The actor has no valid NPC base definition.");
        }
        return actor;
    }

    static void RequireActive(Actor& actor)
    {
        const auto* process = actor.currentProcess;
        if (!process || !process->middleHigh || !process->high || actor.IsDead(false)) {
            throw std::runtime_error("A living actor with an active high process is required.");
        }
        spatial::RequireLoaded3D(actor);
    }

    static DataValue Describe(RE::TESForm* form)
    {
        return forms::Describe(form);
    }

    static Ref Reference(std::optional<std::uint32_t> id)
    {
        if (!id) {
            return nullptr;
        }
        return Ref(LiveForm<RE::TESObjectREFR>(*id));
    }

    static RE::BGSAction* RequireAction(std::uint32_t id)
    {
        return LiveForm<RE::BGSAction>(id);
    }

    static RE::TESObjectCELL* Cell(std::optional<std::uint32_t> id)
    {
        return id ? LiveForm<RE::TESObjectCELL>(*id) : nullptr;
    }

    static RE::TESPackage* RequirePackage(std::uint32_t id)
    {
        return LiveForm<RE::TESPackage>(id);
    }

    static RE::PackageLocation* Location(std::optional<std::uint32_t> id)
    {
        if (!id) {
            return nullptr;
        }
        const auto* package = RequirePackage(*id);
        // The dialogue routine copies each supplied location during the call.
        // Use persistent definitions so both source locations stay alive.
        if (package->IsCreated() || !package->packLoc) {
            throw std::invalid_argument("Expected a persistent package with a location.");
        }
        return package->packLoc;
    }

    static void RequireDialogue(Actor& actor)
    {
        if (!HasDialoguePackage(actor) && !actor.currentProcess->high->dialogTarget.get()) {
            throw std::runtime_error("The actor has no active dialogue.");
        }
    }

    static void RequirePlayerPartner(Actor& actor)
    {
        const auto* player = RE::PlayerCharacter::GetSingleton();
        const auto partner = actor.currentProcess->high->dialogTarget.get();
        if (!player || &actor == player || partner.get() != player) {
            throw std::runtime_error("The actor is not in a conversation with the player.");
        }
    }

    static void RequireNpcDialogue(Actor& actor)
    {
        if (&actor == RE::PlayerCharacter::GetSingleton() || !HasDialoguePackage(actor)) {
            throw std::runtime_error("Only an NPC running a dialogue package can end it.");
        }
    }

    static void RequireDialogueStart(Actor& actor, Actor& target)
    {
        RequireActive(target);
        if (&actor == RE::PlayerCharacter::GetSingleton()) {
            throw std::invalid_argument("Initiate dialogue from the NPC side.");
        }
        if (HasDialoguePackage(actor) || HasDialoguePackage(target)) {
            throw std::runtime_error("One of the actors already has a dialogue package.");
        }
    }

    static void RequireInterrupt(Actor& actor)
    {
        if (!PackageType(actor.currentProcess->middleHigh->runOncePackage)) {
            throw std::runtime_error("The actor has no interrupt package.");
        }
    }

    static Ref Furniture(std::optional<std::uint32_t> id, std::optional<std::uint32_t> index)
    {
        auto reference = Reference(id);
        if (!reference) {
            return nullptr;
        }
        auto* base = reference->GetObjectReference();
        const auto* furniture = base && !base->IsDeleted() ? base->As<RE::TESFurniture>() : nullptr;
        if (!furniture || !reference->Get3D()) {
            throw std::invalid_argument("Expected a loaded furniture reference.");
        }
        if (index && *index >= furniture->markersArray.size()) {
            throw std::invalid_argument("The requested furniture marker does not exist.");
        }
        return reference;
    }

    static void RequireSeatedOrSleeping(Actor& actor)
    {
        const auto state = actor.DoGetSitSleepState();
        if (state != RE::SIT_SLEEP_STATE::kIsSitting && state != RE::SIT_SLEEP_STATE::kIsSleeping) {
            throw std::runtime_error("The actor must be sitting or sleeping.");
        }
    }

    static void RequireFree(Actor& actor)
    {
        if (actor.DoGetSitSleepState() != RE::SIT_SLEEP_STATE::kNormal ||
            actor.interactingState != RE::INTERACTING_STATE::kNotInteracting) {
            throw std::runtime_error("The actor is already interacting.");
        }
    }

    static void RequireInteraction(Actor& actor)
    {
        if (actor.interactingState == RE::INTERACTING_STATE::kNotInteracting &&
            actor.DoGetSitSleepState() == RE::SIT_SLEEP_STATE::kNormal) {
            throw std::runtime_error("The actor is not interacting.");
        }
    }

    static bool PlaceOnMount(Actor& actor)
    {
        const auto mount = actor.GetMountHandle().get();
        if (!mount || mount.get() == &actor || mount->IsDeleted()) {
            throw std::runtime_error("The actor has no current mount.");
        }
        RequireActive(*mount);
        return actor.PutActorOnMountQuick();
    }

    static void RequireFeedTarget(Actor& target, RE::TESObjectREFR* furniture)
    {
        if (furniture && target.currentProcess->GetOccupiedFurniture().get().get() != furniture) {
            throw std::invalid_argument("The target is not using the requested furniture.");
        }
    }
};

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.dialogue",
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
