#include "create_record.h"
#include "form_persistence.h"

namespace f4forge::forms {
namespace {

template<class Index, class Key>
void RemoveDraftEntry(const Index& index, const Key& key, RE::TESForm* draft) noexcept
{
    const auto& [entries, lock] = index;
    const RE::BSAutoWriteLock guard{lock};
    if (entries != nullptr) {
        const auto found = entries->find(key);
        if (found != entries->end() && found->second == draft) {
            entries->erase(found);
        }
    }
}

}

void RollbackDraft(RE::TESForm* form) noexcept
{
    // ID setters can publish a provisional entry before the data handler accepts ownership.
    // Remove only entries pointing to this draft and release both locks before destruction.
    if (form->GetFormID() != 0) {
        RemoveDraftEntry(RE::TESForm::GetAllForms(), form->GetFormID(), form);
    }
    const auto* editorId = form->GetFormEditorID();
    if (editorId != nullptr && *editorId != '\0') {
        RemoveDraftEntry(RE::TESForm::GetAllFormsByEditorID(), RE::BSFixedString(editorId), form);
    }
    // BaseFormComponent supplies a virtual destructor and the engine heap operators.
    std::default_delete<RE::TESForm>{}(form);
}

namespace {

std::shared_ptr<FormPersistence> persistence;

void StartCreation(Channel& channel, const std::filesystem::path&)
{
    auto registry = std::make_shared<FormCreationRegistry>();
    auto archive = std::make_shared<FormPersistence>(channel, registry);
    for (const auto& type : FormTypeRegistration::All()) {
        archive->Add(type);
    }
    archive->Start();
    persistence = std::move(archive);
}

const ComponentRegistration component({"forms.creation", StartCreation, [] {
    persistence.reset();
}});

}
}
