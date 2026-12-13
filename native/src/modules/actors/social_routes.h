#pragma once

#include "spatial_routes.h"
#include <limits>
#include <utility>

namespace f4forge::actors::social {

inline std::int32_t ReadSigned(const DataValue& arguments, const char* name)
{
    const auto& value = arguments.at(name);
    if (value.is_number_unsigned()) {
        const auto limit = (std::numeric_limits<std::int32_t>::max)();
        return static_cast<std::int32_t>(forms::ReadUnsigned(value, name, limit));
    }
    if (!value.is_number_integer() || !std::in_range<std::int32_t>(value.get<std::int64_t>())) {
        throw std::invalid_argument(std::string(name) + " must be a signed 32-bit integer.");
    }
    return value.get<std::int32_t>();
}

// Every related form must have its own identity in the actor's current session.
struct Request {
    const DataValue& arguments;
    std::uint64_t generation;

    std::uint32_t Related(const char* id, const char* session) const
    {
        if (forms::RequiredSession(arguments, session) != generation) {
            throw std::invalid_argument(std::string(id) + " belongs to another session.");
        }
        return forms::RequiredFormId(arguments, id);
    }

    std::uint32_t Target() const
    {
        const auto id = Related("targetFormId", "targetSession");
        if (id == forms::RequiredFormId(arguments, "formId")) {
            throw std::invalid_argument("The target must differ from the actor.");
        }
        return id;
    }

    bool Flag(const char* name) const
    {
        return spatial::ReadBoolean(arguments, name);
    }
};

template<class Engine>
void RegisterRoutes(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;
    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& arguments) -> DataValue {
            const auto generation = session.Require(forms::RequiredSession(arguments, "session"));
            const auto actor = Engine::RequireActor(forms::RequiredFormId(arguments, "formId"));
            return handler(*actor, Request{arguments, generation});
        });
    };

    const auto faction = [](const Request& request) {
        return Engine::RequireFaction(request.Related("factionFormId", "factionSession"));
    };
    add("actors.is_in_faction", [faction](Actor& actor, const Request& request) {
        return actor.IsInFaction(faction(request));
    });
    add("actors.get_crime_tracking_faction", [](Actor& actor, const Request& request) {
        return spatial::Describe<Engine>(actor.GetCrimeTrackingFaction(), request.generation);
    });
    add("actors.get_crime_gold", [faction](Actor& actor, const Request& request) {
        return actor.GetCrimeGoldValue(faction(request));
    });
    add("actors.set_crime_gold", [faction](Actor& actor, const Request& request) {
        const auto maximum = (std::numeric_limits<std::uint32_t>::max)();
        const auto amount = forms::ReadUnsigned(request.arguments.at("amount"), "amount", maximum);
        actor.SetCrimeGoldValue(faction(request), request.Flag("violent"), static_cast<std::uint32_t>(amount));
        return true;
    });
    add("actors.modify_crime_gold", [faction](Actor& actor, const Request& request) {
        const auto delta = ReadSigned(request.arguments, "delta");
        return actor.ModCrimeGoldValue(faction(request), request.Flag("violent"), delta);
    });
    add("actors.remove_crime_gold", [faction](Actor& actor, const Request& request) {
        const auto amount = ReadSigned(request.arguments, "amount");
        actor.RemoveCrimeGoldValue(faction(request), request.Flag("violent"), amount);
        return true;
    });
    add("actors.raise_trespass_alarm", [](Actor& actor, const Request& request) {
        const auto property = Engine::RequireReference(request.Related("propertyFormId", "propertySession"));
        auto* owner = Engine::RequireOwner(request.Related("ownerFormId", "ownerSession"));
        actor.TrespassAlarm(property.get(), owner, ReadSigned(request.arguments, "crime"));
        return true;
    });

    add("actors.send_to_prison", [faction](Actor& actor, const Request& request) {
        auto* jail = faction(request);
        const auto removeItems = request.Flag("removeItems");
        Engine::RequireJail(actor, *jail, removeItems);
        actor.GoToPrison(jail, removeItems, request.Flag("realJail"));
        return true;
    });
    add("actors.pay_fine", [faction](Actor& actor, const Request& request) {
        auto* authority = faction(request);
        const auto move = request.Flag("moveToMarker");
        const auto confiscate = request.Flag("removeStolenItems");
        Engine::RequireFine(actor, *authority, move, confiscate);
        actor.PayFine(authority, move, confiscate);
        return true;
    });
    add("actors.serve_prison_time", [](Actor& actor, const Request&) {
        Engine::RequireSentence(actor);
        actor.ServePrisonTime();
        return true;
    });

    add("actors.is_hostile_to", [](Actor& actor, const Request& request) {
        const auto target = Engine::RequireActor(request.Target());
        return actor.GetHostileToActor(target.get());
    });
    add("actors.is_valid_target", [](Actor& actor, const Request& request) {
        const auto target = Engine::RequireReference(request.Target());
        return actor.CheckValidTarget(*target);
    });
    add("actors.get_combat_style", [](Actor& actor, const Request& request) {
        return spatial::Describe<Engine>(actor.GetCombatStyle(), request.generation);
    });
    add("actors.has_combat_group", [](Actor& actor, const Request&) {
        return actor.GetCombatGroup() != nullptr;
    });
    add("actors.shares_combat_group", [](Actor& actor, const Request& request) {
        const auto target = Engine::RequireActor(request.Target());
        const auto* group = actor.GetCombatGroup();
        return group != nullptr && group == target->GetCombatGroup();
    });
    add("actors.force_detection", [](Actor& actor, const Request& request) {
        const auto time = spatial::ReadNumber(request.arguments, "time");
        if (time < 0) {
            throw std::invalid_argument("Detection time must be nonnegative.");
        }
        const auto target = Engine::RequireActor(request.Target());
        Engine::RequireActive(actor, *target);
        actor.ForceDetect(target.get(), request.Flag("forceLineOfSight"), time);
        return true;
    });
    add("actors.calculate_detection", [](Actor& actor, const Request& request) {
        const auto target = Engine::RequireActor(request.Target());
        Engine::RequireActive(actor, *target);
        auto result = Engine::InitialDetection();
        actor.CalculateDetectionFormula(target.get(), &result);
        return DataValue{
            {"visualLevel", result.detectionLevel.visualLevel},
            {"soundLevel", result.detectionLevel.soundLevel},
            {"typeCode", std::to_underlying(result.detectionType)},
            {"detectedLocation", spatial::CopyPoint(result.detectedLocation)},
            {"hasLineOfSight", result.LOS},
            {"hasOmnidirectionalLineOfSight", result.LOS360},
            {"targetObserved", result.targetObserved}
        };
    });
}

}
