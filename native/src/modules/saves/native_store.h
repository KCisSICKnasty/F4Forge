#pragma once

#include "save_data_store.h"

namespace f4forge::saves {

// Access the same native co-save as the SDK without calling back into the channel.
SaveDataStore& NativeStore() noexcept;
std::optional<std::uint32_t> ResolveSavedFormId(std::uint32_t id);

}
