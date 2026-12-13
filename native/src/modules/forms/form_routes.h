#pragma once

#include "components.h"
#include "engine.h"
#include "routes.h"

namespace f4forge::forms {

// Publish a complete group only after all registrations have succeeded.
class FormComponent final {
public:
    using Register = void (*)(RouteSet&);

    FormComponent(std::string name, Register install)
        : registration_({std::move(name),
            [this, install](Channel& channel, const std::filesystem::path&) {
                auto routes = std::make_unique<RouteSet>(channel);
                install(*routes);
                routes_ = std::move(routes);
            },
            [this] { routes_.reset(); }})
    {
    }

    FormComponent(const FormComponent&) = delete;
    FormComponent& operator=(const FormComponent&) = delete;

private:
    std::unique_ptr<RouteSet> routes_;
    ComponentRegistration registration_;
};

template<class Handler>
Channel::Handler OnForm(Handler handle)
{
    return [handle](const DataValue& arguments) {
        World().Require(RequiredSession(arguments, "session"));
        return WithForm(RequiredFormId(arguments, "formId"), [&](RE::TESForm& form) -> DataValue {
            return handle(form, arguments);
        });
    };
}

inline DataValue FormResult(RE::TESForm* form, std::uint64_t session)
{
    auto result = Describe(form);
    if (!result.is_null()) {
        result["session"] = session;
    }
    return result;
}

}
