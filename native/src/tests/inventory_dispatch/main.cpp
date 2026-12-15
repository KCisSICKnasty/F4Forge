#include "../../modules/inventory/events/containers.h"
#include "../../modules/inventory/events/inventory_dispatch.h"
#include <chrono>
#include <future>
#include <iostream>
#include <stdexcept>
#include <thread>

namespace {

using namespace f4forge::game_events;
const auto gameThread = std::this_thread::get_id();
std::function<void()> pending;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

void Notify()
{
    Host().Invoke([] {
        const ContainerChange change{0, 0x14, 0xFF000001, 2, 0};
        DispatchInventoryEvent([change] {
            ContainerChanged(Host(), change);
        });
    });
}

void Deliver()
{
    auto callback = std::exchange(pending, {});
    Require(static_cast<bool>(callback), "No deferred event was posted.");
    callback();
}

void CheckDispatch(f4forge::Channel& channel)
{
    int deliveries = 0;
    channel.Events().Subscribe("game.container.changed", [&](const f4forge::DataValue& data) {
        if (std::this_thread::get_id() == gameThread && data.at("itemFormId") == 0xFF000001u) {
            ++deliveries;
        }
    });
    Notify();
    Require(deliveries == 1 && !pending, "Game-thread delivery must stay synchronous.");

    // The outer event owns the same dispatch lane as an inventory command.
    // Always release it before joining a blocked worker, including on regression.
    std::future<void> worker;
    bool returned = false;
    channel.Events().Subscribe("test.busy", [&](const f4forge::DataValue&) {
        worker = std::async(std::launch::async, Notify);
        returned = worker.wait_for(std::chrono::seconds(2)) == std::future_status::ready;
    });
    channel.Events().Publish("test.busy", nullptr);
    worker.get();
    Require(returned && deliveries == 1, "Worker waited for the busy dispatch lane.");
    Deliver();
    Require(deliveries == 2, "The queued event lost its copied payload.");

    std::async(std::launch::async, Notify).get();
    ++inventoryGeneration;
    Deliver();
    Require(deliveries == 2, "A previous world's event was delivered.");

    std::async(std::launch::async, Notify).get();
    Host().Stop();
    Deliver();
    Require(deliveries == 2, "A queued event survived shutdown.");
}

}

bool f4forge::threading::IsGameThread()
{
    return std::this_thread::get_id() == gameThread;
}

void f4forge::threading::Queue(std::function<void()> task)
{
    // One worker at a time. The test joins it before accessing the captured task.
    pending = std::move(task);
}

int main()
{
    f4forge::Channel channel;
    try {
        Host().Start(channel, {});
        Host().Dispatch({static_cast<std::uint32_t>(MessageType::GameDataReady), &channel, 0});
        CheckDispatch(channel);
        return 0;
    } catch (const std::exception& error) {
        Host().Stop();
        std::cerr << error.what() << '\n';
        return 1;
    }
}
