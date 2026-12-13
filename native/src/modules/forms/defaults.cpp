#include "form_routes.h"

namespace f4forge::forms {
namespace {

std::size_t DefaultIndex(const DataValue& arguments)
{
    constexpr auto count = std::to_underlying(RE::DEFAULT_OBJECT::kTotal);
    static_assert(count == decltype(RE::DEFAULT_OBJECT_DATA::GetDefaultObjectData())::extent);
    return ReadUnsigned(arguments.at("index"), "index", count - 1);
}

const FormComponent component("forms.defaults", [](RouteSet& routes) {
    routes.Add("forms.default_slot", [](const DataValue& arguments) {
        World().Require();
        const auto index = DefaultIndex(arguments);
        const auto& data = RE::DEFAULT_OBJECT_DATA::GetDefaultObjectData()[index];
        return DataValue{{"name", data.name != nullptr ? data.name : ""},
            {"typeId", std::to_underlying(*data.type)},
            {"uniqueId", data.uniqueID},
            {"category", std::to_underlying(*data.doType)}};
    });
    routes.Add("forms.default_object", [](const DataValue& arguments) {
        const auto session = World().Require();
        const auto slot = static_cast<RE::DEFAULT_OBJECT>(DefaultIndex(arguments));
        const auto* manager = RE::BGSDefaultObjectManager::GetSingleton();
        if (manager == nullptr) {
            throw std::runtime_error("The default object manager is unavailable.");
        }
        return FormResult(manager->GetDefaultObject(slot), session);
    });
    routes.Add("forms.resolve_default", OnForm([](RE::TESForm& form, const DataValue& arguments) {
        auto* record = form.As<RE::BGSDefaultObject>();
        if (record == nullptr) {
            throw std::invalid_argument("A default object record is required.");
        }
        return FormResult(record->GetForm(), RequiredSession(arguments, "session"));
    }));
    routes.Add("forms.factory", [](const DataValue& arguments) -> DataValue {
        World().Require();
        const auto factories = RE::IFormFactory::GetFormFactories();
        const auto index = ReadUnsigned(arguments.at("typeId"), "typeId", factories.size() - 1);
        const auto* factory = factories[index];
        if (factory == nullptr) {
            return nullptr;
        }
        const auto* objectName = factory->GetObjectName();
        const auto* formName = factory->GetFormName();
        return {{"typeId", std::to_underlying(factory->GetFormID())},
            {"formName", formName != nullptr ? formName : ""},
            {"objectName", objectName != nullptr ? DataValue(objectName) : DataValue(nullptr)},
            {"objectType", std::to_underlying(factory->GetObjectType())},
            {"category", std::to_underlying(factory->GetObjectCategory())},
            {"hasPropertyBridge", factory->GetPropertyBridge() != nullptr}};
    });
});

}
}
