#pragma once

#include "../forms/arguments.h"
#include "../forms/service.h"
#include <cmath>

namespace f4forge::actors {

enum class ValueKind { Current, Base, Permanent };

struct ValueBackend {
    std::function<float(std::uint32_t, std::uint32_t, ValueKind)> actorValue;
    std::function<void(std::uint32_t, std::uint32_t, float)> setBaseValue;
};

inline void RegisterValues(RouteSet& routes, forms::Session& session, const ValueBackend& backend)
{
    routes.Add("forms.actor_value", [&session, backend](const DataValue& arguments) {
        session.Require(forms::RequiredSession(arguments, "session"));
        session.Require(forms::RequiredSession(arguments, "actorValueSession"));
        const auto kind = arguments.at("kind").get<std::string>();
        ValueKind valueKind;
        if (kind == "current") {
            valueKind = ValueKind::Current;
        } else if (kind == "base") {
            valueKind = ValueKind::Base;
        } else if (kind == "permanent") {
            valueKind = ValueKind::Permanent;
        } else {
            throw std::invalid_argument("Unsupported actor value kind.");
        }
        const auto actorId = forms::RequiredFormId(arguments, "formId");
        const auto valueId = forms::RequiredFormId(arguments, "actorValueFormId");
        return backend.actorValue(actorId, valueId, valueKind);
    });
    routes.Add("forms.set_base_value", [&session, backend](const DataValue& arguments) {
        session.Require(forms::RequiredSession(arguments, "session"));
        session.Require(forms::RequiredSession(arguments, "actorValueSession"));
        const auto value = arguments.at("value").get<float>();
        if (!std::isfinite(value)) {
            throw std::invalid_argument("Actor value must be finite.");
        }
        const auto actorId = forms::RequiredFormId(arguments, "formId");
        const auto valueId = forms::RequiredFormId(arguments, "actorValueFormId");
        backend.setBaseValue(actorId, valueId, value);
        return true;
    });
}

}
