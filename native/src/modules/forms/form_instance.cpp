#include "form_instance.h"
#include "object_retention.h"
#include "form_routes.h"
#include <cmath>

namespace f4forge::forms {

bool WithInstanceCopy(RE::TESBoundObject& object, const InstanceVisitor& visit)
{
    RequireEngineThread();
    if (!visit) {
        throw std::invalid_argument("An instance visitor is required.");
    }

    RE::AlchemyItem* created = nullptr;
    if (object.IsCreated() && object.Is<RE::AlchemyItem>()) {
        created = object.As<RE::AlchemyItem>();
        if (created == nullptr || RE::BGSCreatedObjectManager::GetSingleton() == nullptr) {
            throw std::runtime_error("The created alchemy item cannot be retained.");
        }
    }
    // The CommonLib policy calls IncrementRef and DecrementRef on the manager
    // for created alchemy items only. Release it after the ordinary object guard.
    const RE::CreatedObjPtr<RE::AlchemyItem> potion(created);
    return VisitNewInstance(object, [&](RE::TBO_InstanceData* raw) {
        const RE::BSTSmartPointer<RE::TBO_InstanceData> instance(raw);
        visit(*instance);
    });
}

namespace {

const FormComponent component("forms.instance_copy", [](RouteSet& routes) {
    routes.Add("forms.preview_instance", OnForm([](RE::TESForm& form, const DataValue&) {
        auto* object = form.As<RE::TESBoundObject>();
        if (object == nullptr) {
            throw std::invalid_argument("A bound object is required.");
        }
        DataValue result = nullptr;
        WithInstanceCopy(*object, [&](RE::TBO_InstanceData& instance) {
            const auto weight = instance.GetWeight();
            if (!std::isfinite(weight)) {
                throw std::runtime_error("The instance weight is not finite.");
            }
            result = DataValue{{"weight", weight}, {"value", instance.GetValue()}, {"health", instance.GetHealth()}};
        });
        return result;
    }));
});

}
}
