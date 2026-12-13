#include "related_form.h"

namespace f4forge::forms {
namespace {

RE::BGSDynamicPersistenceManager& Persistence()
{
    auto* manager = RE::BGSDynamicPersistenceManager::GetSingleton();
    if (manager == nullptr) {
        throw std::runtime_error("The dynamic persistence manager is unavailable.");
    }
    return *manager;
}

const FormComponent component("forms.form_components", [](RouteSet& routes) {
    routes.Add("forms.components", OnForm([](RE::TESForm& form, const DataValue&) {
        const auto* preview = form.GetPreviewTransform();
        DataValue previewType = nullptr;
        DataValue transformId = nullptr;
        if (preview != nullptr) {
            previewType = preview->GetFormComponentType();
            if (preview->transform != nullptr) {
                transformId = preview->transform->GetFormID();
            }
        }
        return DataValue{{"componentType", form.GetFormComponentType()},
            {"previewComponentType", previewType},
            {"transformId", transformId},
            {"hasObjectTemplate", form.GetObjectTemplate() != nullptr}};
    }));
    routes.Add("forms.numeric_id", OnForm([](RE::TESForm& form, const DataValue&) {
        // Encode into a local index. The live form's identity is never reassigned.
        RE::BGSNumericIDIndex index{};
        index.SetNumericID(form.GetFormID());
        return DataValue{{"value", index.GetNumericID()},
            {"isCreated", index.IsCreated()},
            {"isDefault", index.IsDefault()}};
    }));
    routes.Add("forms.by_numeric_id", [](const DataValue& arguments) {
        const auto session = World().Require();
        auto* form = RE::TESForm::GetFormByNumericID(RequiredFormId(arguments, "numericId"));
        return FormResult(form, session);
    });
    routes.Add("forms.promote_reference", OnFormPair([](RE::TESForm& form, RE::TESForm& owner, const DataValue&) {
        auto& reference = RequireType<RE::TESObjectREFR>(form);
        if (!reference.GetAllowPromoteToPersistent()) {
            return false;
        }
        return Persistence().PromoteReference(&reference, &owner);
    }));
    routes.Add("forms.demote_reference", OnFormPair([](RE::TESForm& form, RE::TESForm& owner, const DataValue& arguments) {
        auto& reference = RequireType<RE::TESObjectREFR>(form);
        const auto allowActors = arguments.at("allowActors").get<bool>();
        return Persistence().DemoteReference(&reference, &owner, allowActors);
    }));
});

}
}
