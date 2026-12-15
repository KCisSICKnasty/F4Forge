#include "../create_record.h"

namespace f4forge::forms {
namespace {

void Apply(RE::TESObjectMISC& item, RE::TESObjectMISC* source, const DataValue& fields)
{
    const MiscItemFields overrides(fields);
    if (source != nullptr) {
        // Copy into a privately owned draft so registration happens exactly once.
        RecordData::Copy(item, *source);
        // The engine's MISC copy leaves component values at their factory defaults.
        // Copy the supported fields explicitly before applying zero or empty overrides.
        item.fullName = source->fullName;
        item.SetFormWeight(source->GetFormWeight());
        item.value = source->value;
        const auto* model = source->GetModel();
        if (model != nullptr) {
            item.SetModel(model);
        }
    }
    if (overrides.name) {
        item.fullName = *overrides.name;
    }
    if (overrides.model) {
        item.SetModel(overrides.model->c_str());
    }
    if (overrides.weight) {
        item.SetFormWeight(*overrides.weight);
    }
    if (overrides.value) {
        item.value = *overrides.value;
    }
}

const FormTypeRegistration registration({
    .signature = "MISC",
    .route = "forms.create_misc",
    .create = Create<RE::TESObjectMISC, Apply, false>,
    .inventoryItem = [](std::uint32_t id) -> RE::TESBoundObject* {
        return RE::TESForm::GetFormByID<RE::TESObjectMISC>(id);
    }
});

}
}
