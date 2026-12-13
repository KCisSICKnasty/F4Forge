#include "form_factory.h"

namespace f4forge::forms {

// Compile all draft operations against the engine types, including those
// exercised only with an isolated data handler in the standalone tests.
template class DraftRecord<RE::TESForm, RE::TESDataHandler>;

namespace {

void ValidateType(RE::ENUM_FORM_ID type)
{
    if (type <= RE::ENUM_FORM_ID::kNONE || type >= RE::ENUM_FORM_ID::kTotal) {
        throw std::invalid_argument("Invalid factory form type.");
    }
}

RE::IFormFactory& Factory(RE::ENUM_FORM_ID type)
{
    RequireEngineThread();
    ValidateType(type);
    auto* factory = RE::IFormFactory::GetFormFactories()[std::to_underlying(type)];
    if (factory == nullptr || factory->GetFormID() != type) {
        throw std::runtime_error("No matching form factory is registered.");
    }
    return *factory;
}

void ValidateName(const std::string& name)
{
    if (name.empty() || name.size() > 256 || name.find('\0') != std::string::npos) {
        throw std::invalid_argument("A nonempty record name of at most 256 bytes is required.");
    }
}

}

DefaultFactoryInfo DescribeDefaultFactory()
{
    // Dispatch through the registered DFOB factory, including its overrides.
    const auto& factory = Factory(RE::BGSDefaultObject::FORM_ID);
    const auto* formName = factory.GetFormName();
    const auto* objectName = factory.GetObjectName();
    return {factory.GetFormID(), formName ? formName : "", objectName ? objectName : "",
        factory.GetObjectType(), factory.GetObjectCategory()};
}

FormDraft NewDefaultRecord(FormDraft::Rollback rollback)
{
    return NewRecord(rollback, RE::BGSDefaultObject::FORM_ID);
}

FormDraft NewNamedDefault(FormDraft::Rollback rollback, const std::string& name,
    RE::ENUM_FORM_ID type, const std::optional<std::string>& description)
{
    ValidateType(type);
    ValidateName(name);
    if (description && (description->size() > 4096 || description->find('\0') != std::string::npos)) {
        throw std::invalid_argument("Invalid default record description.");
    }
    return FormDraft(rollback, [&] {
        if (description) {
            return RE::DefaultObjectFormFactory::Create(name.c_str(), description->c_str(), type);
        }
        return RE::DefaultObjectFormFactory::Create(name.c_str(), type);
    });
}

FormDraft NewKeywordRecord(FormDraft::Rollback rollback)
{
    return FormDraft(rollback, [] {
        auto* factory = RE::ConcreteFormFactory<RE::BGSKeyword>::GetFormFactory();
        if (factory == nullptr || factory->GetFormID() != RE::BGSKeyword::FORM_ID) {
            throw std::runtime_error("The keyword factory is unavailable.");
        }
        return factory->Create();
    });
}

FormDraft NewRecord(FormDraft::Rollback rollback, RE::ENUM_FORM_ID type)
{
    return FormDraft(rollback, [type] { return Factory(type).DoCreate(); });
}

FormDraft DuplicateRecord(FormDraft::Rollback rollback, RE::TESForm& source, bool copyEditorId, CopyMap& copies)
{
    return FormDraft(rollback, [&] {
        if (copies.find(&source) != copies.end()) {
            throw std::invalid_argument("The copy map already contains this record.");
        }
        auto* result = source.CreateDuplicateForm(copyEditorId, &copies);
        if (result == &source) {
            throw std::runtime_error("The engine returned the original form.");
        }
        return result;
    });
}

bool AssignEditorId(FormDraft& draft, const std::string& editorId)
{
    auto& form = draft.Get();
    ValidateName(editorId);
    const auto* existing = RE::TESForm::GetFormByEditorID(RE::BSFixedString(editorId));
    if (existing != nullptr && existing != &form) {
        throw std::invalid_argument("Another form already owns the editor ID.");
    }
    if (!form.SetFormEditorID(editorId.c_str())) {
        return false;
    }
    const auto* actual = form.GetFormEditorID();
    return actual != nullptr && editorId == actual;
}

}
