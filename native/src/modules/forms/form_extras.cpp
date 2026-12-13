#include "form_extras.h"

namespace f4forge::forms {

void AttachExtra(RE::BaseExtraList& list, std::unique_ptr<RE::BSExtraData>& entry)
{
    InsertExtra(list, entry);
}

void AttachExtra(RE::ExtraDataList& list, std::unique_ptr<RE::BSExtraData>& entry)
{
    InsertExtra(list, entry);
}

std::unique_ptr<RE::BSExtraData> DetachExtra(RE::BaseExtraList& list, RE::EXTRA_DATA_TYPE type)
{
    return ExtractExtra(list, type);
}

std::unique_ptr<RE::BSExtraData> DetachExtra(RE::ExtraDataList& list, RE::EXTRA_DATA_TYPE type)
{
    return ExtractExtra(list, type);
}

std::unique_ptr<RE::ExtraHealth> DetachHealth(RE::ExtraDataList& list)
{
    return ExtractTypedExtra<RE::ExtraHealth>(list);
}

void CopyExtras(RE::ExtraDataList& emptyDestination, const RE::ExtraDataList& source)
{
    RequireEngineThread();
    if (&emptyDestination == &source) {
        throw std::invalid_argument("Extra data copy requires two different lists.");
    }
    for (int index = 0; index < RE::EXTRA_DATA_TYPE::kTotal; ++index) {
        if (emptyDestination.HasType(static_cast<RE::EXTRA_DATA_TYPE>(index))) {
            throw std::invalid_argument("The destination extra data list must be empty.");
        }
    }
    emptyDestination.CopyList(&source);
}

}
