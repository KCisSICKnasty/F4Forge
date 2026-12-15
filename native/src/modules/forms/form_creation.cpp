#include "form_creation.h"
#include "form_factory.h"
#include "form_persistence.h"
#include "form_lifecycle.h"
#include "form_routes.h"
#include "recipe_record.h"
#include "related_form.h"
#include <RE/L/LoadingMenu.h>

namespace f4forge::forms {
namespace {

using f4forge::forms::Apply;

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

void Rollback(RE::TESForm* form) noexcept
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

void Apply(RE::TESGlobal& global, RE::TESGlobal* source, const DataValue& fields)
{
    if (source != nullptr) {
        global.value = source->value;
    }
    if (const auto value = ReadFormNumberField(fields, "value")) {
        global.value = *value;
    }
}

void Apply(RE::BGSKeyword& keyword, RE::BGSKeyword* source, const DataValue&)
{
    if (source != nullptr) {
        RecordData::Copy(keyword, *source);
    }
}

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

template<class T>
std::uint32_t Register(const FormDeclaration& request, T* source, const DataValue& fields)
{
    auto* data = RE::TESDataHandler::GetSingleton();
    if (data == nullptr || data->clearingData || data->loadingFiles) {
        throw std::runtime_error("The game data handler is unavailable for form registration.");
    }

    auto draft = NewRecord(Rollback, T::FORM_ID);
    auto& form = RequireType<T>(draft.Get());
    RecordData::Initialize(form);
    Apply(form, source, fields);

    if constexpr (std::same_as<T, RE::BGSKeyword> || std::same_as<T, RE::TESGlobal>) {
        if (!AssignEditorId(draft, request.Key())) {
            throw std::runtime_error("The engine rejected the editor ID.");
        }
    }

    // Some factories assign an ID during initialization. Never replace another record's ID.
    const auto occupied = [data](std::uint32_t id) {
        return data->IsFormIDInuse(id) || RE::TESForm::GetFormByID(id) != nullptr;
    };
    // Managed handles must resolve through the engine index on every call.
    const auto assigned = form.GetFormID();
    const bool needsIndex = assigned == 0 || RE::TESForm::GetFormByID(assigned) == nullptr;
    if (needsIndex || (request.saved != 0 && assigned != request.saved)) {
        const auto id = AvailableFormId(request.saved, data->nextID, occupied);
        draft.AssignId(*data, id, false);
    }
    const auto id = form.GetFormID();
    const auto* existing = RE::TESForm::GetFormByID(id);
    if (!IsCreatedFormId(id) || (request.saved != 0 && id != request.saved) || existing != &form) {
        throw std::runtime_error("The engine did not index the new form under the requested ID.");
    }

    RecordData::Finish(form);
    if (!draft.Register(*data)) {
        throw std::runtime_error("The engine rejected form registration.");
    }
    return id;
}

template<class T>
DataValue Create(FormCreationRegistry& registry, const DataValue& args)
{
    const auto session = World().Require();
    // A cell transition can pump game-thread tasks without a PreLoadGame notification.
    // Reject the request before touching a source or allocating a draft. Never wait here.
    const auto* ui = RE::UI::GetSingleton();
    if (ui != nullptr && ui->GetMenuOpen<RE::LoadingMenu>()) {
        throw std::runtime_error("Cannot create a form while the loading menu is open.");
    }
    const FormDeclaration request(args);
    T* source = nullptr;
    if (request.source != 0) {
        World().Require(RequiredSession(args, "sourceSession"));
        source = RE::TESForm::GetFormByID<T>(request.source);
        if (source == nullptr || source->IsDeleted() || source->GetFormType() != T::FORM_ID) {
            throw std::invalid_argument("The source form is missing, deleted or of a different type.");
        }
    }
    const auto& fields = args.at("fields");
    if constexpr (std::same_as<T, RE::BGSConstructibleObject>) {
        if (RecipeFields(fields).HasReferences()) {
            World().Require(RequiredSession(args, "referenceSession"));
        }
    }
    const auto type = RE::TESForm::GetFormTypeString(T::FORM_ID);
    const auto id = registry.GetOrCreate(session, request, type, fields, [&] {
        return Register(request, source, fields);
    });
    auto* form = RE::TESForm::GetFormByID<T>(id);
    if (form == nullptr || form->IsDeleted() || form->GetFormType() != T::FORM_ID) {
        throw std::runtime_error("The registered form is no longer available.");
    }
    return FormResult(form, session);
}

const FormComponent recipeQueries("forms.recipes", [](RouteSet& routes) {
    routes.Add("forms.constructible_object", OnForm(ReadRecipe));
});

std::shared_ptr<FormPersistence> persistence;

void StartCreation(Channel& channel, const std::filesystem::path&)
{
    auto registry = std::make_shared<FormCreationRegistry>();
    auto archive = std::make_shared<FormPersistence>(channel, registry);
    archive->Add("COBJ", "forms.create_cobj", [registry](const DataValue& args) {
        return Create<RE::BGSConstructibleObject>(*registry, args);
    });
    archive->Add("MISC", "forms.create_misc", [registry](const DataValue& args) {
        return Create<RE::TESObjectMISC>(*registry, args);
    });
    archive->Add("GLOB", "forms.create_glob", [registry](const DataValue& args) {
        return Create<RE::TESGlobal>(*registry, args);
    });
    archive->Add("KYWD", "forms.create_kywd", [registry](const DataValue& args) {
        return Create<RE::BGSKeyword>(*registry, args);
    });
    archive->Add("FLST", "forms.create_flst", [registry](const DataValue& args) {
        return Create<RE::BGSListForm>(*registry, args);
    });
    archive->Start();
    persistence = std::move(archive);
}

const ComponentRegistration component({"forms.creation", StartCreation, [] {
    persistence.reset();
}});

}
}
