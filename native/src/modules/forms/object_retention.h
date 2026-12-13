#pragma once

#include "engine_access.h"

namespace f4forge::forms {

// This guard balances the object's own virtual count. A created potion also
// needs a separate manager reference for the duration of the operation.
template<class Object>
class ObjectRetention final {
public:
    explicit ObjectRetention(Object& object) : object_(object)
    {
        RequireEngineThread();
        object_.IncRef();
    }

    ~ObjectRetention()
    {
        object_.DecRef();
    }

    ObjectRetention(const ObjectRetention&) = delete;
    ObjectRetention& operator=(const ObjectRetention&) = delete;

private:
    Object& object_;
};

template<class Object, class Visit>
bool VisitNewInstance(Object& object, Visit visit)
{
    const ObjectRetention hold(object);
    const auto* base = object.GetBaseInstanceData();
    if (base == nullptr) {
        return false;
    }
    auto* instance = object.CreateInstanceData(base);
    if (instance == nullptr) {
        return false;
    }
    if (instance == base) {
        throw std::runtime_error("The engine returned a borrowed base instance instead of a copy.");
    }
    visit(instance);
    return true;
}

}
