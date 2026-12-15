#include "../create_record.h"

namespace f4forge::forms {
namespace {

void Apply(RE::TESGlobal& global, RE::TESGlobal* source, const DataValue& fields)
{
    if (source != nullptr) {
        global.value = source->value;
    }
    if (const auto value = ReadFormNumberField(fields, "value")) {
        global.value = *value;
    }
}

void ValidateState(const DataValue& state)
{
    if (!state.is_number() || !std::isfinite(state.get<float>())) {
        throw std::invalid_argument("Invalid saved global value.");
    }
}

DataValue Capture(const ArchivedForm& record)
{
    const auto* global = RE::TESForm::GetFormByID<RE::TESGlobal>(record.Id());
    return global ? DataValue(global->value) : record.state;
}

void Restore(const ArchivedForm& record, const FormRecords&)
{
    if (auto* global = RE::TESForm::GetFormByID<RE::TESGlobal>(record.Id())) {
        global->value = record.state.get<float>();
    }
}

const FormTypeRegistration registration({
    .signature = "GLOB",
    .route = "forms.create_glob",
    .create = Create<RE::TESGlobal, Apply, true>,
    .archive = {.validateState = ValidateState},
    .capture = Capture,
    .restore = Restore
});

}
}
