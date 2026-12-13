#pragma once

#include "engine_access.h"
#include <memory>

namespace f4forge::forms {

// Only for an exclusively owned list. No other thread may change the list
// between the membership test and CommonLib's internal write lock.
template<class List, class Extra>
void InsertExtra(List& list, std::unique_ptr<Extra>& entry)
{
    RequireEngineThread();
    if (!entry || entry->next != nullptr) {
        throw std::invalid_argument("An unlinked extra data item is required.");
    }
    const auto type = entry->GetExtraType();
    if (type <= decltype(type)::kNone || type >= decltype(type)::kTotal || list.HasType(type)) {
        throw std::invalid_argument("Invalid or duplicate extra data type.");
    }
    list.AddExtra(entry.get());
    static_cast<void>(entry.release());
}

template<class List, class Type>
void CheckRemoval(const List& list, Type type)
{
    RequireEngineThread();
    if (type <= Type::kNone || type >= Type::kTotal) {
        throw std::invalid_argument("Invalid extra data type.");
    }
    const auto* entry = list.GetByType(type);
    // The pinned BaseExtraList stores the address of the last next field.
    // RemoveExtra compares its value with the node instead of its address.
    // Freeing that node would leave the next append writing through a stale pointer.
    if (entry != nullptr && entry->next == nullptr) {
        throw std::logic_error("This CommonLib version cannot safely detach the final extra data node.");
    }
}

template<class List, class Type>
auto ExtractExtra(List& list, Type type)
{
    CheckRemoval(list, type);
    auto entry = list.RemoveExtra(type);
    if (entry) {
        entry->next = nullptr;
    }
    return entry;
}

template<class Extra, class List>
std::unique_ptr<Extra> ExtractTypedExtra(List& list)
{
    CheckRemoval(list, Extra::TYPE);
    auto entry = list.template RemoveExtra<Extra>();
    if (entry) {
        entry->next = nullptr;
    }
    return entry;
}

}
