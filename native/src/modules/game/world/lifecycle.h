#pragma once

#include "route_set.h"
#include "../../threading/game_thread.h"
#include <memory>
#include <optional>

namespace f4forge::game::world
{
// Events, queries and queued checks share the channel's recursive dispatch lane.
// Only the game-thread check reads engine objects. A world ID is reserved even
// in the main menu so a caller can wait for the first world without missing it.
class Lifecycle final : public std::enable_shared_from_this<Lifecycle>
{
public:
    using Probe = std::function<bool(std::optional<std::uint64_t>)>;
    using Schedule = std::function<void(bool delayed)>;

    Lifecycle(Channel& channel, Probe probe, Schedule schedule) :
        channel_(channel), routes_(channel), probe_(std::move(probe)), schedule_(std::move(schedule))
    {}

    ~Lifecycle()
    {
        for (const auto registration : subscriptions_)
        {
            channel_.Events().Unsubscribe(registration);
        }
    }

    void Start()
    {
        routes_.Add("game.world.get_readiness", [this](const DataValue&) {
            // A background caller can pin the ID before dispatch. Revalidate
            // engine state in the same game-thread turn as the operation.
            if (ready_ && threading::IsGameThread() && !probe_(restoredSession_))
            {
                ready_ = false;
                RequestCheck(true);
            }
            return DataValue{{"worldId", worldId_}, {"isReady", ready_}};
        });

        Watch("game.data.ready", [this](const DataValue& data) {
            dataReady_ = data.at("ready").get<bool>();
            if (!dataReady_)
            {
                Transition(Phase::Idle);
                return;
            }
            RequestCheck();
        });
        Watch("game.new", [this](const DataValue&) {
            Transition(Phase::Entered);
            RequestCheck();
        });
        Watch("game.save.loading", [this](const DataValue&) {
            Transition(Phase::Loading);
        });
        Watch("game.save.loaded", [this](const DataValue& data) {
            if (!data.at("success").get<bool>())
            {
                Transition(Phase::Idle);
                return;
            }
            if (phase_ != Phase::Loading)
            {
                Transition(Phase::Loading);
            }
            phase_ = Phase::Restoring;
        });
        Watch("game.forms.restored", [this](const DataValue& data) {
            if (phase_ == Phase::Restoring)
            {
                restoredSession_ = data.at("session").get<std::uint64_t>();
                phase_ = Phase::Entered;
                RequestCheck();
            }
        });
        Watch("game.menu.changed", [this](const DataValue& data) {
            const auto& menu = data.at("menuName");
            const auto opening = data.at("opening").get<bool>();
            if (menu == "MainMenu" && opening)
            {
                Transition(Phase::Idle);
            }
            else if (menu == "LoadingMenu" || menu == "MainMenu")
            {
                if (menu == "LoadingMenu")
                {
                    loading_ = opening;
                }
                ready_ = false;
                RequestCheck();
            }
        });
        Watch("game.player.cell.changed", [this](const DataValue&) {
            // Console travel from the main menu can skip both F4SE entry messages.
            // A cell is only a hint. Never skip a load or its co-save restoration.
            if (phase_ == Phase::Idle && dataReady_)
            {
                phase_ = Phase::ProbingEntry;
            }
            RequestCheck();
        });
    }

    void Check()
    {
        channel_.Dispatch([this](const DataValue&) -> DataValue {
            scheduled_ = false;
            if (!CanCheck())
            {
                return nullptr;
            }
            if (!probe_(restoredSession_))
            {
                // The last menu notification can precede player placement.
                RequestCheck(true);
                return nullptr;
            }
            phase_ = Phase::Entered;
            ready_ = true;
            const bool firstEntry = !announced_;
            announced_ = true;
            channel_.Events().Publish("game.world.ready", {{"worldId", worldId_}, {"firstEntry", firstEntry}});
            return nullptr;
        });
    }

private:
    enum class Phase
    {
        Idle,
        ProbingEntry,
        Loading,
        Restoring,
        Entered
    };

    void Watch(std::string name, EventChannel::Handler handler)
    {
        subscriptions_.reserve(subscriptions_.size() + 1);
        const auto registration = channel_.Events().Subscribe(std::move(name),
            [weak = weak_from_this(), handler = std::move(handler)](const DataValue& data) {
                if (const auto owner = weak.lock())
                {
                    handler(data);
                }
            });
        subscriptions_.push_back(registration);
    }

    void Transition(Phase next)
    {
        const bool leaving = phase_ != Phase::Idle && phase_ != Phase::ProbingEntry;
        phase_ = next;
        ready_ = false;
        announced_ = false;
        restoredSession_.reset();
        if (next == Phase::Idle)
        {
            loading_ = false;
        }
        if (leaving)
        {
            const auto previous = worldId_++;
            channel_.Events().Publish("game.world.unloading", {{"worldId", previous}});
        }
    }

    bool CanCheck() const
    {
        const bool canEnter = phase_ == Phase::Entered || phase_ == Phase::ProbingEntry;
        return dataReady_ && canEnter && !loading_ && !ready_;
    }

    void RequestCheck(bool delayed = false)
    {
        // A queued probe has no session payload. It checks the latest state
        // even if several transitions occur before the dispatcher runs it.
        if (CanCheck() && !scheduled_)
        {
            schedule_(delayed);
            scheduled_ = true;
        }
    }

    Channel& channel_;
    RouteSet routes_;
    Probe probe_;
    Schedule schedule_;
    std::vector<std::uint64_t> subscriptions_;
    std::optional<std::uint64_t> restoredSession_;
    std::uint64_t worldId_ = 1;
    Phase phase_ = Phase::Idle;
    bool dataReady_ = false;
    bool loading_ = false;
    bool ready_ = false;
    bool announced_ = false;
    bool scheduled_ = false;
};
}
