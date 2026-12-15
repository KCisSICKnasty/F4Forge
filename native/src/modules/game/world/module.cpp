#include "lifecycle.h"
#include "../../forms/engine.h"
#include "components.h"
#include <RE/M/MainMenu.h>
#include <chrono>
#include <condition_variable>
#include <thread>

namespace f4forge::game::world
{
namespace
{
bool WorldAvailable(std::optional<std::uint64_t> restoredSession)
{
    if (!threading::IsGameThread() || !RE::Main::QGameDataLoaded())
    {
        return false;
    }
    try
    {
        forms::World().Require(restoredSession.value_or(0));
    }
    catch (const std::runtime_error&)
    {
        // A load may invalidate the forms session before its event is delivered.
        return false;
    }
    const auto* ui = RE::UI::GetSingleton();
    if (!ui || ui->GetMenuOpen<RE::MainMenu>() || ui->GetMenuOpen<RE::LoadingMenu>())
    {
        return false;
    }
    const auto* player = RE::PlayerCharacter::GetSingleton();
    return player && player->GetParentCell();
}

// Only the shared dispatcher runs probes. A timer wakes it when player placement
// lags the last event, without posting continuously into the window message pump.
class Monitor final
{
public:
    explicit Monitor(Channel& channel) :
        lifecycle_(std::make_shared<Lifecycle>(channel, WorldAvailable, [this](bool delayed) {
            if (delayed || !PostCheck())
            {
                RequestRetry();
            }
        }))
    {
        lifecycle_->Start();
    }

private:
    bool PostCheck() const
    {
        try
        {
            threading::Queue([weak = std::weak_ptr(lifecycle_)] {
                if (const auto lifecycle = weak.lock())
                {
                    lifecycle->Check();
                }
            });
            return true;
        }
        catch (const std::exception&)
        {
            // The engine window may not be available during early startup.
            return false;
        }
    }

    void RequestRetry()
    {
        std::lock_guard lock(gate_);
        if (!timer_.joinable())
        {
            timer_ = std::jthread([this](std::stop_token stop) {
                RunTimer(stop);
            });
        }
        retry_ = true;
        wake_.notify_one();
    }

    void RunTimer(std::stop_token stop)
    {
        using namespace std::chrono_literals;
        std::unique_lock lock(gate_);
        while (wake_.wait(lock, stop, [this] { return retry_; }))
        {
            wake_.wait_for(lock, stop, 100ms, [] { return false; });
            if (stop.stop_requested())
            {
                return;
            }
            retry_ = !PostCheck();
        }
    }

    std::shared_ptr<Lifecycle> lifecycle_;
    std::mutex gate_;
    std::condition_variable_any wake_;
    bool retry_ = false;
    std::jthread timer_;
};

std::unique_ptr<Monitor> monitor;

// Start before game_events so its leases drain before the monitor is released.
const ComponentRegistration component({
    "game.world",
    [](Channel& channel, const std::filesystem::path&) {
        monitor = std::make_unique<Monitor>(channel);
    },
    [] {
        monitor.reset();
    }
});
}
}
