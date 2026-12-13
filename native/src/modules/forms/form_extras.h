#pragma once

#include "extra_ownership.h"
#include <RE/Fallout.h>

namespace f4forge::forms {

// These structural edits require private lists and engine-allocated nodes.
void AttachExtra(RE::BaseExtraList& list, std::unique_ptr<RE::BSExtraData>& entry);
void AttachExtra(RE::ExtraDataList& list, std::unique_ptr<RE::BSExtraData>& entry);
std::unique_ptr<RE::BSExtraData> DetachExtra(RE::BaseExtraList& list, RE::EXTRA_DATA_TYPE type);
std::unique_ptr<RE::BSExtraData> DetachExtra(RE::ExtraDataList& list, RE::EXTRA_DATA_TYPE type);
std::unique_ptr<RE::ExtraHealth> DetachHealth(RE::ExtraDataList& list);
void CopyExtras(RE::ExtraDataList& emptyDestination, const RE::ExtraDataList& source);

}
