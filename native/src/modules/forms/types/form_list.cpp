#include "../create_record.h"

namespace f4forge::forms {
namespace {

void Apply(RE::BGSListForm& list, RE::BGSListForm* source, const DataValue&)
{
    if (source != nullptr) {
        // Include resolved script additions without sharing the source's mutable arrays.
        source->ForEachForm([&](RE::TESForm* entry) {
            list.arrayOfForms.push_back(entry);
            return RE::BSContainer::ForEachResult::kContinue;
        });
    }
}

void ValidateState(const DataValue& state)
{
    if (!state.is_array()) {
        throw std::invalid_argument("Expected saved form list entries.");
    }
    for (const auto& entry : state) {
        ReadUnsigned(entry, "entry", UINT32_MAX);
    }
}

void VisitEntries(DataValue& state, const VisitReference& visit)
{
    for (auto& entry : state) {
        visit(entry);
    }
}

DataValue Capture(const ArchivedForm& record)
{
    if (const auto* list = RE::TESForm::GetFormByID<RE::BGSListForm>(record.Id())) {
        auto entries = DataValue::array();
        list->ForEachForm([&](const RE::TESForm* entry) {
            entries.push_back(entry->GetFormID());
            return RE::BSContainer::ForEachResult::kContinue;
        });
        return entries;
    }
    return record.state;
}

bool MatchesLoadedList(const ArchivedForm& record)
{
    if (!record.state.is_array() || record.state.empty()) {
        return false;
    }
    auto* list = RE::TESForm::GetFormByID<RE::BGSListForm>(record.Id());
    if (!list || list->IsDeleted() || !list->IsCreated()) {
        return false;
    }

    // The engine can restore script-added lists itself. Compare raw IDs since
    // some of their targets may still be waiting for a factory in this pass.
    auto ids = DataValue::array();
    for (const auto* entry : list->arrayOfForms) {
        if (!entry) {
            return false;
        }
        ids.push_back(entry->GetFormID());
    }
    if (list->scriptAddedTempForms) {
        for (const auto id : *list->scriptAddedTempForms) {
            ids.push_back(id);
        }
    }
    return ids == record.state;
}

void Restore(const ArchivedForm& record, const FormRecords& restored)
{
    if (MatchesLoadedList(record)) {
        return;
    }
    auto* list = RE::TESForm::GetFormByID<RE::BGSListForm>(record.Id());
    if (!list) {
        throw std::runtime_error("Restored list is missing.");
    }
    // Materialize links only after all declarations exist, including mutual list references.
    RE::BSTArray<RE::TESForm*> entries;
    for (const auto& value : record.state) {
        const auto id = value.get<std::uint32_t>();
        if (IsCreatedFormId(id) && !restored.contains(id)) {
            continue;
        }
        if (auto* entry = RE::TESForm::GetFormByID(id); entry && !entry->IsDeleted()) {
            entries.push_back(entry);
        }
    }
    list->arrayOfForms = std::move(entries);
    if (list->scriptAddedTempForms) {
        list->scriptAddedTempForms->clear();
    }
    list->scriptAddedFormCount = 0;
}

const FormTypeRegistration registration({
    .signature = "FLST",
    .route = "forms.create_flst",
    .create = Create<RE::BGSListForm, Apply, false>,
    .archive = {.validateState = ValidateState, .visitState = VisitEntries},
    .capture = Capture,
    .matches = MatchesLoadedList,
    .restore = Restore
});

}
}
