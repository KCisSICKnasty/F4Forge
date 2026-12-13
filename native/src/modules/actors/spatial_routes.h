#pragma once

#include "spatial_values.h"
#include "../forms/routes.h"

namespace f4forge::actors::spatial {

template<class Actor>
void RequireLoaded3D(Actor& actor)
{
    if (actor.Get3D() == nullptr) {
        throw std::runtime_error("This operation requires loaded actor 3D.");
    }
}

template<class Engine, class Form>
DataValue Describe(Form* form, std::uint64_t generation)
{
    if (form == nullptr || form->IsDeleted()) {
        return nullptr;
    }
    auto snapshot = Engine::Describe(form);
    snapshot["session"] = generation;
    return snapshot;
}

template<class Engine>
DataValue DescribeMount(typename Engine::Handle handle, std::uint64_t generation)
{
    if (!handle) {
        return nullptr;
    }
    const auto mount = handle.get();
    return Describe<Engine>(mount.get(), generation);
}

template<class Engine>
void SetMount(typename Engine::Actor& actor, const DataValue& arguments, std::uint64_t generation)
{
    // A missing field is malformed input. Only an explicit null pair clears a mount.
    if (arguments.at("mountFormId").is_null() && arguments.at("mountSession").is_null()) {
        actor.SetLastRiddenMount(typename Engine::Handle{});
        return;
    }

    const auto id = forms::RequiredFormId(arguments, "mountFormId");
    if (forms::RequiredSession(arguments, "mountSession") != generation || id == actor.GetFormID()) {
        throw std::invalid_argument("The mount must be another actor in the current session.");
    }
    const auto mount = Engine::Resolve(id);
    if (!mount) {
        throw std::invalid_argument("Expected a live mount actor.");
    }
    const auto handle = Engine::GetHandle(mount.get());
    if (!handle) {
        throw std::runtime_error("The selected mount has no actor handle.");
    }
    const auto resolvedMount = handle.get();
    if (resolvedMount.get() != mount.get()) {
        throw std::runtime_error("Could not resolve the mount's actor handle.");
    }
    actor.SetLastRiddenMount(handle);
}

template<class Engine>
void RegisterRoutes(forms::RouteSet& routes, forms::Session& session)
{
    using Actor = typename Engine::Actor;
    using Point = typename Engine::Point;

    const auto add = [&](std::string name, auto handler) {
        routes.Add(std::move(name), [&session, handler](const DataValue& arguments) -> DataValue {
            const auto generation = session.Require(forms::RequiredSession(arguments, "session"));
            const auto id = forms::RequiredFormId(arguments, "formId");
            const auto actor = Engine::Resolve(id);
            if (!actor) {
                throw std::invalid_argument("Expected a live actor reference: " + std::to_string(id));
            }
            return handler(*actor, arguments, generation);
        });
    };

    add("actors.get_heading", [](Actor& actor, const DataValue&, std::uint64_t) {
        return CheckedResult(actor.GetHeading());
    });
    add("actors.get_eye_heading", [](Actor& actor, const DataValue&, std::uint64_t) {
        return CheckedResult(actor.GetEyeHeading());
    });
    add("actors.get_eye_angles", [](Actor& actor, const DataValue&, std::uint64_t) {
        float heading = 0;
        float looking = 0;
        actor.GetEyeAngles(heading, looking);
        return DataValue{{"heading", CheckedResult(heading)}, {"looking", CheckedResult(looking)}};
    });
    add("actors.get_current_eye_level", [](Actor& actor, const DataValue&, std::uint64_t) {
        return CheckedResult(actor.GetCurrentEyeLevel());
    });
    add("actors.get_eye_vector", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        const auto includeOffset = ReadBoolean(arguments, "includeCameraOffset");
        RequireLoaded3D(actor);
        Point origin{};
        Point direction{};
        actor.GetEyeVector(origin, direction, includeOffset);
        return DataValue{{"origin", CopyPoint(origin)}, {"direction", CopyPoint(direction)}};
    });
    add("actors.get_aim_vector", [](Actor& actor, const DataValue&, std::uint64_t) {
        RequireLoaded3D(actor);
        Point direction{};
        actor.GetAimVector(direction);
        return CopyPoint(direction);
    });
    add("actors.get_line_of_sight_position", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        const auto location = forms::ReadUnsigned(arguments.at("location"), "location", 4);
        RequireLoaded3D(actor);
        return CopyPoint(actor.CalculateLOSLocation(static_cast<typename Engine::Location>(location)));
    });
    add("actors.is_at_point", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        const auto point = ReadPoint<Point>(arguments.at("point"));
        const auto radius = ReadNumber(arguments, "radius");
        if (radius < 0) {
            throw std::invalid_argument("Radius must be nonnegative.");
        }
        const auto expand = ReadBoolean(arguments, "expandRadius");
        const auto testHeight = ReadBoolean(arguments, "alwaysTestHeight");
        return actor.IsAtPoint(point, radius, expand, testHeight);
    });

    add("actors.get_alpha", [](Actor& actor, const DataValue&, std::uint64_t) {
        RequireLoaded3D(actor);
        return CheckedResult(actor.GetAlpha());
    });
    add("actors.get_3d_update_flag", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        const auto flag = static_cast<typename Engine::UpdateFlag>(ReadUpdateFlag(arguments));
        return actor.Get3DUpdateFlag(flag);
    });
    add("actors.get_body_part_data", [](Actor& actor, const DataValue&, std::uint64_t generation) {
        return Describe<Engine>(actor.GetBodyPartData(), generation);
    });
    add("actors.get_mount", [](Actor& actor, const DataValue&, std::uint64_t generation) {
        return DescribeMount<Engine>(actor.GetMountHandle(), generation);
    });
    add("actors.get_last_ridden_mount", [](Actor& actor, const DataValue&, std::uint64_t generation) {
        return DescribeMount<Engine>(actor.QLastRiddenMount(), generation);
    });

    add("actors.set_heading", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        actor.SetHeading(ReadNumber(arguments, "heading"));
        return true;
    });
    add("actors.set_sneaking", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        return actor.SetSneaking(ReadBoolean(arguments, "sneaking"));
    });
    add("actors.set_alpha", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        const auto alpha = ReadNumber(arguments, "alpha");
        if (alpha < 0 || alpha > 1) {
            throw std::invalid_argument("Alpha must be between zero and one.");
        }
        RequireLoaded3D(actor);
        actor.SetAlpha(alpha);
        return true;
    });
    add("actors.set_refraction", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        const auto enabled = ReadBoolean(arguments, "enabled");
        const auto power = ReadNumber(arguments, "power");
        RequireLoaded3D(actor);
        actor.SetRefraction(enabled, power);
        return true;
    });
    add("actors.set_position", [](Actor& actor, const DataValue& arguments, std::uint64_t) {
        const auto point = ReadPoint<Point>(arguments.at("position"));
        const auto updateController = ReadBoolean(arguments, "updateCharacterController");
        actor.SetPosition(point, updateController);
        return true;
    });
    add("actors.set_last_ridden_mount", [](Actor& actor, const DataValue& arguments, std::uint64_t generation) {
        SetMount<Engine>(actor, arguments, generation);
        return true;
    });
    add("actors.set_starting_position", [](Actor& actor, const DataValue&, std::uint64_t) {
        actor.SetActorStartingPosition();
        return true;
    });
}

}
