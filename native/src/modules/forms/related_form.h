#pragma once

#include "form_routes.h"

namespace f4forge::forms {

template<class Handler>
Channel::Handler OnFormPair(Handler handle)
{
    return OnForm([handle](RE::TESForm& form, const DataValue& arguments) {
        World().Require(RequiredSession(arguments, "otherSession"));
        return WithForm(RequiredFormId(arguments, "otherId"), [&](RE::TESForm& other) -> DataValue {
            return handle(form, other, arguments);
        });
    });
}

template<class T>
T& RequireType(RE::TESForm& form)
{
    auto* typed = form.As<T>();
    if (typed == nullptr) {
        throw std::invalid_argument("The supplied form does not have the required type or component.");
    }
    return *typed;
}

}
