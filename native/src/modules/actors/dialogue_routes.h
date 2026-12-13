#pragma once

#include "social_routes.h"
#include <optional>
#include <utility>

namespace f4forge::actors::dialogue {

using social::Request;

inline std::optional<std::uint32_t> OptionalForm(const Request& request, const char* id, const char* session)
{
    if (request.arguments.at(id).is_null() && request.arguments.at(session).is_null()) {
        return std::nullopt;
    }
    return request.Related(id, session);
}

inline float Distance(const Request& request, const char* name)
{
    const auto value = spatial::ReadNumber(request.arguments, name);
    if (value < 0) {
        throw std::invalid_argument(std::string(name) + " must be nonnegative.");
    }
    return value;
}

inline std::uint32_t ReadUInt32(const Request& request, const char* name)
{
    return static_cast<std::uint32_t>(forms::ReadUnsigned(request.arguments.at(name), name, UINT32_MAX));
}

template<class Engine>
DataValue PlaySound(typename Engine::Actor& actor, const Request& request)
{
    const auto& value = request.arguments.at("editorName");
    if (!value.is_string()) {
        throw std::invalid_argument("Expected a sound editor name.");
    }
    const auto name = value.get<std::string>();
    if (name.find_first_not_of(" \t\r\n") == std::string::npos || name.find('\0') != std::string::npos) {
        throw std::invalid_argument("The sound editor name is empty or contains a null character.");
    }
    // No native sound handle escapes this call. Decline looping playback until
    // the channel can associate an audio lifetime with the calling plugin.
    if (request.arguments.contains("loop") && request.Flag("loop")) {
        throw std::invalid_argument("Only one-shot sounds are supported.");
    }
    typename Engine::SoundHandle sound{};
    actor.PlaySoundByEditorName(sound, name.c_str(), false, ReadUInt32(request, "usageFlags"));
    const bool valid = sound.IsValid();
    if (valid && sound.IsEnvelopeLoop()) {
        sound.Stop();
        throw std::runtime_error("The selected sound has a looping envelope.");
    }
    return {{"valid", valid}, {"playing", valid && sound.IsPlaying()}};
}

template<class Engine>
void RegisterRoutes(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;
    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& input) -> DataValue {
            const auto generation = session.Require(forms::RequiredSession(input, "session"));
            const auto actor = Engine::RequireActor(forms::RequiredFormId(input, "formId"));
            return handler(*actor, Request{input, generation});
        });
    };
    const auto command = [&](std::string name, auto handler) {
        add(std::move(name), [handler](Actor& actor, const Request& request) -> DataValue {
            Engine::RequireActive(actor);
            return handler(actor, request);
        });
    };

    add("actors.get_response", [](Actor& actor, const Request&) {
        const auto& response = actor.GetResponseString();
        return std::string(response.c_str());
    });
    add("actors.get_speaking_archetype", [](Actor& actor, const Request& request) {
        return spatial::Describe<Engine>(actor.GetSpeakingAnimArchType(), request.generation);
    });
    add("actors.is_speaking_done", [](Actor& actor, const Request&) {
        return actor.QSpeakingDone();
    });
    command("actors.set_speaking_done", [](Actor& actor, const Request& request) {
        Engine::RequireDialogue(actor);
        actor.SetSpeakingDone(request.Flag("done"));
        return actor.QSpeakingDone();
    });
    command("actors.set_in_dialogue_with_player", [](Actor& actor, const Request& request) {
        Engine::RequirePlayerPartner(actor);
        actor.SetInDialoguewithPlayer(request.Flag("inDialogue"));
        return true;
    });
    command("actors.end_dialogue", [](Actor& actor, const Request&) {
        Engine::RequireNpcDialogue(actor);
        actor.EndDialogue();
        return true;
    });
    command("actors.start_dialogue", [](Actor& actor, const Request& request) {
        const auto target = Engine::RequireActor(request.Target());
        Engine::RequireDialogueStart(actor, *target);
        auto* first = Engine::Location(OptionalForm(request, "locationPackageFormId", "locationPackageSession"));
        auto* second = Engine::Location(OptionalForm(request, "secondaryLocationPackageFormId",
            "secondaryLocationPackageSession"));
        return actor.InitiateDialogue(target.get(), first, second);
    });
    command("actors.update_voice_timer", [](Actor& actor, const Request& request) {
        Engine::RequireDialogue(actor);
        if (actor.QSpeakingDone() || !std::isfinite(actor.voiceTimer) || actor.voiceTimer <= 0) {
            throw std::runtime_error("An active speech line with a positive voice timer is required.");
        }
        actor.UpdateVoiceTimer(request.Flag("force"));
        if (!std::isfinite(actor.voiceTimer)) {
            throw std::runtime_error("The voice timer is no longer finite.");
        }
        return actor.voiceTimer;
    });

    command("actors.end_interrupt_package", [](Actor& actor, const Request& request) {
        Engine::RequireInterrupt(actor);
        actor.EndInterruptPackage(request.Flag("notRunOnceDialogue"));
        return true;
    });
    command("actors.start_do_nothing_package", [](Actor& actor, const Request&) {
        actor.InitiateDoNothingPackage();
        return true;
    });
    command("actors.start_get_up_package", [](Actor& actor, const Request&) {
        Engine::RequireSeatedOrSleeping(actor);
        actor.InitiateGetUpPackage();
        return true;
    });
    command("actors.start_flee", [](Actor& actor, const Request& request) {
        const auto source = Engine::Reference(request.Related("fleeFromFormId", "fleeFromSession"));
        if (source.get() == &actor) {
            throw std::invalid_argument("An actor cannot flee from itself.");
        }
        auto* cell = Engine::Cell(OptionalForm(request, "destinationCellFormId", "destinationCellSession"));
        const auto destination = Engine::Reference(OptionalForm(request, "destinationFormId", "destinationSession"));
        if (cell && destination && destination->GetParentCell() != cell) {
            throw std::invalid_argument("The destination reference belongs to another cell.");
        }
        const auto from = Distance(request, "fromDistance");
        const auto to = Distance(request, "toDistance");
        actor.InitiateFlee(source.get(), request.Flag("runOnce"), request.Flag("knows"),
            request.Flag("combatMode"), cell, destination.get(), from, to);
        return true;
    });
    command("actors.assign_package", [](Actor& actor, const Request& request) {
        auto* package = Engine::RequirePackage(request.Related("packageFormId", "packageSession"));
        const auto created = request.Flag("created");
        if (created != package->IsCreated()) {
            throw std::invalid_argument("The created flag must match the actual package origin.");
        }
        actor.PutCreatedPackage(package, request.Flag("temporary"), created, request.Flag("allowFromFurniture"));
        return true;
    });

    command("actors.place_in_furniture", [](Actor& actor, const Request& request) {
        const auto index = ReadUInt32(request, "markerIndex");
        const auto id = request.Related("furnitureFormId", "furnitureSession");
        const auto furniture = Engine::Furniture(id, index);
        Engine::RequireFree(actor);
        return actor.PutActorInChairBedQuick(furniture.get(), index);
    });
    command("actors.place_on_mount", [](Actor& actor, const Request&) {
        return Engine::PlaceOnMount(actor);
    });
    command("actors.stop_interaction", [](Actor& actor, const Request& request) {
        Engine::RequireInteraction(actor);
        actor.StopInteractingQuick(request.Flag("instance"), request.Flag("moveActor"), request.Flag("update3D"));
        return true;
    });
    command("actors.perform_action", [](Actor& actor, const Request& request) {
        auto* action = Engine::RequireAction(request.Related("actionFormId", "actionSession"));
        const auto target = Engine::Reference(OptionalForm(request, "targetFormId", "targetSession"));
        return actor.PerformAction(action, target.get());
    });
    command("actors.play_sound", PlaySound<Engine>);

    command("actors.set_cannibal", [](Actor& actor, const Request& request) {
        actor.SetCannibal(request.Flag("enabled"));
        return actor.GetCannibal();
    });
    command("actors.set_vampire_feed", [](Actor& actor, const Request& request) {
        actor.SetVampireFeed(request.Flag("enabled"));
        return actor.GetVampireFeed();
    });
    command("actors.start_cannibal_package", [](Actor& actor, const Request& request) {
        const auto target = Engine::RequireActor(request.Target());
        spatial::RequireLoaded3D(*target);
        if (!target->IsDead(false)) {
            throw std::invalid_argument("The cannibal package requires a dead target.");
        }
        actor.InitiateCannibalPackage(target.get());
        return true;
    });
    command("actors.start_vampire_feed_package", [](Actor& actor, const Request& request) {
        const auto target = Engine::RequireActor(request.Target());
        Engine::RequireActive(*target);
        const auto id = OptionalForm(request, "furnitureFormId", "furnitureSession");
        const auto furniture = Engine::Furniture(id, std::nullopt);
        Engine::RequireFeedTarget(*target, furniture.get());
        actor.InitiateVampireFeedPackage(target.get(), furniture.get());
        return true;
    });
}

}
