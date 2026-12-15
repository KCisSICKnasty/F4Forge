#pragma once

#include "../../game_events/runtime.h"
#include "../../threading/game_thread.h"
#include <atomic>
#include <utility>

namespace f4forge::game_events {

// The shared dispatcher handles framework restarts. A save change can also
// invalidate queued events without restarting the framework.
inline std::atomic<std::uint64_t> inventoryGeneration = 0;

// Call under a Runtime::Invoke lease. BSTEventSource holds its lock while
// invoking the sink. A worker must not wait for the dispatch lane while the
// game thread may be inside an inventory command waiting for that same lock.
template<class Callback>
void DispatchInventoryEvent(Callback callback)
{
    if (threading::IsGameThread()) {
        callback();
        return;
    }

    const auto generation = inventoryGeneration.load();
    threading::Queue([generation, callback = std::move(callback)] {
        Host().Invoke([&] {
            if (inventoryGeneration.load() == generation && Host().DataReady()) {
                callback();
            }
        });
    });
}

}
