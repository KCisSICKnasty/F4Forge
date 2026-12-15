#pragma once

#include "form_factory.h"
#include "form_lifecycle.h"
#include "form_type.h"
#include "related_form.h"
#include <RE/L/LoadingMenu.h>

namespace f4forge::forms {

void RollbackDraft(RE::TESForm* form) noexcept;

template<class T, auto ApplyFields, bool AssignIdentity>
std::uint32_t Register(const FormDeclaration& request, T* source, const DataValue& fields)
{
    auto* data = RE::TESDataHandler::GetSingleton();
    if (data == nullptr || data->clearingData || data->loadingFiles) {
        throw std::runtime_error("The game data handler is unavailable for form registration.");
    }

    auto draft = NewRecord(RollbackDraft, T::FORM_ID);
    auto& form = RequireType<T>(draft.Get());
    RecordData::Initialize(form);
    ApplyFields(form, source, fields);

    if constexpr (AssignIdentity) {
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

template<class T, auto ApplyFields, bool AssignIdentity>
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
    const auto type = RE::TESForm::GetFormTypeString(T::FORM_ID);
    const auto id = registry.GetOrCreate(session, request, type, fields, [&] {
        return Register<T, ApplyFields, AssignIdentity>(request, source, fields);
    });
    auto* form = RE::TESForm::GetFormByID<T>(id);
    if (form == nullptr || form->IsDeleted() || form->GetFormType() != T::FORM_ID) {
        throw std::runtime_error("The registered form is no longer available.");
    }
    return FormResult(form, session);
}

}
