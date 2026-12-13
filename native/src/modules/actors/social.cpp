#include "social_routes.h"
#include "../diagnostics/store.h"
#include "../forms/engine.h"
#include "components.h"
#include <F4SE/Version.h>
#include <REL/ID.h>
#include <cstring>

namespace f4forge::actors::social {
namespace {

template<class T>
T* RequireForm(std::uint32_t id)
{
    auto* form = RE::TESForm::GetFormByID<T>(id);
    if (form == nullptr || form->IsDeleted()) {
        throw std::invalid_argument("The related form is missing, deleted or of the wrong type.");
    }
    return form;
}

RE::PlayerCharacter& RequirePlayer(RE::Actor& actor)
{
    auto* player = RE::PlayerCharacter::GetSingleton();
    if (player == nullptr || player != &actor) {
        throw std::invalid_argument("Only the player can pay a fine or serve a prison sentence.");
    }
    return *player;
}

void RequireMarker(RE::TESObjectREFR* reference, const char* message)
{
    if (reference == nullptr || reference->IsDeleted()) {
        throw std::runtime_error(message);
    }
}

struct Engine {
    using Actor = RE::Actor;

    static RE::NiPointer<Actor> RequireActor(std::uint32_t id)
    {
        RE::NiPointer<Actor> actor(RequireForm<Actor>(id));
        auto* base = actor->GetObjectReference();
        if (base == nullptr || base->IsDeleted() || base->GetFormType() != RE::ENUM_FORM_ID::kNPC_) {
            throw std::runtime_error("The actor has no valid NPC base definition.");
        }
        return actor;
    }

    static RE::NiPointer<RE::TESObjectREFR> RequireReference(std::uint32_t id)
    {
        return RE::NiPointer<RE::TESObjectREFR>(RequireForm<RE::TESObjectREFR>(id));
    }

    static RE::TESFaction* RequireFaction(std::uint32_t id)
    {
        return RequireForm<RE::TESFaction>(id);
    }

    static RE::TESForm* RequireOwner(std::uint32_t id)
    {
        auto* owner = RE::TESForm::GetFormByID(id);
        if (owner == nullptr || owner->IsDeleted() ||
            (owner->GetFormType() != RE::ENUM_FORM_ID::kFACT && owner->GetFormType() != RE::ENUM_FORM_ID::kNPC_)) {
            throw std::invalid_argument("Expected a faction or NPC definition as property owner.");
        }
        return owner;
    }

    static DataValue Describe(RE::TESForm* form)
    {
        return forms::Describe(form);
    }

    static void RequireJail(Actor& actor, const RE::TESFaction& faction, bool removeItems)
    {
        RequirePlayer(actor);
        const auto& data = faction.crimeData;
        RequireMarker(data.factionJailMarker, "The faction has no live jail marker.");
        if (removeItems) {
            RequireMarker(data.factionPlayerInventoryContainer, "Missing prisoner inventory container.");
            RequireMarker(data.factionStolenContainer, "Missing stolen item container.");
        }
    }

    static void RequireFine(Actor& actor, const RE::TESFaction& faction, bool move, bool confiscate)
    {
        RequirePlayer(actor);
        if (move) {
            RequireMarker(faction.crimeData.factionWaitMarker, "The faction has no live wait marker.");
        }
        if (confiscate) {
            RequireMarker(faction.crimeData.factionStolenContainer, "Missing stolen item container.");
        }
    }

    static void RequireSentence(Actor& actor)
    {
        const auto& player = RequirePlayer(actor);
        auto* faction = player.currentPrisonFaction;
        if (faction == nullptr || faction->IsDeleted() || player.jailSentence == 0) {
            throw std::runtime_error("There is no active prison sentence.");
        }
        RequireMarker(faction->crimeData.factionJailMarker, "The prison has no live jail marker.");
    }

    static void RequireActive(Actor& actor, Actor& target)
    {
        if (actor.currentProcess == nullptr || target.currentProcess == nullptr) {
            throw std::runtime_error("Detection requires two active actor processes.");
        }
        spatial::RequireLoaded3D(actor);
        spatial::RequireLoaded3D(target);
    }

    static RE::DetectionData InitialDetection()
    {
        if (REX::FModule::GetExecutingModule().GetFileVersion() != F4SE::RUNTIME_1_11_240) {
            throw std::runtime_error("Detection initialization is verified only for Fallout 4 1.11.240.");
        }

        // CommonLib exposes the layout only. Use the initializer called by the engine
        // immediately before CalculateDetectionFormula, including its default location.
        const auto address = REL::ID(2235149).address();
        constexpr std::uint8_t prefix[] = {
            0x33, 0xD2, 0x48, 0x8B, 0xC1, 0x89, 0x11, 0xC7, 0x41, 0x04, 0xFF, 0xFF, 0x7F, 0xFF
        };
        diagnostics::CheckCode(address);
        diagnostics::CheckReadable(address, sizeof(prefix));
        if (std::memcmp(reinterpret_cast<const void*>(address), prefix, sizeof(prefix)) != 0) {
            throw std::runtime_error("Unexpected detection initializer.");
        }

        using Initialize = RE::DetectionData* (*)(RE::DetectionData*);
        RE::DetectionData data{};
        const auto initialize = reinterpret_cast<Initialize>(address);
        if (initialize(&data) != &data) {
            throw std::runtime_error("Detection initialization failed.");
        }
        return data;
    }
};

std::unique_ptr<forms::RouteSet>& ActiveRoutes()
{
    static std::unique_ptr<forms::RouteSet> routes;
    return routes;
}

const ComponentRegistration component({
    "actors.social",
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
