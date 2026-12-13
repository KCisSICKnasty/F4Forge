#pragma once

#include "component_access.h"
#include <RE/Fallout.h>

namespace f4forge::forms {

using RecordData = RecordLifecycle<RE::TESForm>;
using RecordComponent = ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::TESForm>;
using DescriptionComponent = ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::TESDescription>;
using KeywordComponent = ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::BGSKeywordForm>;
using PreviewComponent = ComponentAccess<RE::BaseFormComponent, RE::TESForm, RE::BGSPreviewTransform>;

// Only the engine owns these parameters, including any additional quest or
// package scope in the condition context. Clearing requires an exclusive list.
bool EvaluateCondition(RE::TESConditionItem& item, RE::ConditionCheckParams& context);
void ClearOwnedConditions(RE::TESCondition& conditions);

// Borrow an existing engine preload request. The enclosing request owns all
// dependencies until engine IO completes. This is not a dispatch queue.
void PreloadModels(RE::BGSPreloadable& component, void* request, RE::IO_TASK_PRIORITY priority,
    RE::QueuedFile& parent, const RE::TBO_InstanceData* instance);

}
