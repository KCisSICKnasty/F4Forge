#include "form_lifecycle.h"

namespace f4forge::forms {

template struct RecordLifecycle<RE::TESForm>;
template struct ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::TESForm>;
template struct ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::TESDescription>;
template struct ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::BGSKeywordForm>;
template struct ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::BGSPreviewTransform>;

bool EvaluateCondition(RE::TESConditionItem& item, RE::ConditionCheckParams& context)
{
    RequireEngineThread();
    if (context.actionRef == nullptr || context.extraFormCount > std::size(context.extraForms)) {
        throw std::invalid_argument("Invalid condition subject or extra form count.");
    }
    return item.IsTrue(context);
}

void ClearOwnedConditions(RE::TESCondition& conditions)
{
    RequireEngineThread();
    if (conditions) {
        conditions.ClearAllConditionItems();
    }
}

void PreloadModels(RE::BGSPreloadable& component, void* request, RE::IO_TASK_PRIORITY priority,
    RE::QueuedFile& parent, const RE::TBO_InstanceData* instance)
{
    RequireEngineThread();
    if (request == nullptr) {
        throw std::invalid_argument("An engine model preload request is required.");
    }
    component.QueueModelsImpl(request, priority, &parent, instance);
}

}
