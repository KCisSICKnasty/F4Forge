#include "../../modules/game_exit/hook.h"
#include "../../modules/game_events/runtime.h"
#include "../../modules/threading/game_thread.h"
#include "components.h"
#include <intrin.h>
#include <algorithm>
#include <array>
#include <iostream>
#include <thread>

namespace {

const auto gameThread = std::this_thread::get_id();
bool failThreadCheck = false;
std::uintptr_t caller = 0;
std::vector<std::string> calls;
int returns = 0;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

void CheckExitSite()
{
    // A synthetic image with two relative calls. No executable game files are required.
    std::array<std::uint8_t, 80> image{};
    constexpr std::uint8_t instructions[] = {
        0xE8, 0x10, 0, 0, 0, // loop at 0x30
        0xE8, 0x1B, 0, 0, 0  // shutdown at 0x40
    };
    constexpr std::uint8_t prologue[] = {0x40, 0x56, 0x57, 0x41, 0x55, 0x48, 0x83, 0xEC, 0x40};
    std::ranges::copy(instructions, image.begin() + 0x1B);
    std::ranges::copy(prologue, image.begin() + 0x40);
    const auto entry = reinterpret_cast<std::uintptr_t>(image.data());
    const auto verify = [entry] {
        return f4forge::game_exit::VerifyExitSite(entry, entry + 0x30, entry + 0x40);
    };
    Require(verify() == entry + 0x25, "Incorrect return address for engine shutdown.");
    for (const auto index : {0x1B, 0x1C, 0x20, 0x21, 0x40}) {
        image[index] ^= 1;
        bool rejected = false;
        try {
            verify();
        } catch (const std::runtime_error&) {
            rejected = true;
        }
        Require(rejected, "A modified game exit site was accepted.");
        image[index] ^= 1;
    }
}

__declspec(noinline) void EngineShutdown()
{
    caller = reinterpret_cast<std::uintptr_t>(_ReturnAddress());
    calls.emplace_back("engine");
}

__declspec(noinline) void ExitGame()
{
    EngineShutdown();
    ++returns; // Keep the call site distinct from a tail call.
}

void CheckEngineShutdown()
{
    f4forge::Channel channel;
    f4forge::Components components;
    f4forge::game_events::Runtime events;
    const f4forge::ComponentRegistration native({
        "events",
        [&](auto& hostChannel, const auto&) { events.Start(hostChannel, {}); },
        [&] {
            events.Stop();
            calls.emplace_back("native");
        }
    });
    const f4forge::ComponentRegistration sdk({
        "sdk",
        [](auto&, const auto&) {},
        [] {
            calls.emplace_back("sdk");
            ExitGame();
            throw std::runtime_error("Simulated SDK stop failure.");
        },
        f4forge::ComponentPhase::Sdk
    });

    // Capture the real return address before installing the production detour.
    ExitGame();
    const auto expectedCaller = caller;
    calls.clear();
    components.Start(channel, {});
    f4forge::game_exit::InstallHook(EngineShutdown, expectedCaller, components, [](std::string_view) noexcept {});

    EngineShutdown();
    std::thread worker(ExitGame);
    worker.join();
    failThreadCheck = true;
    ExitGame();
    failThreadCheck = false;
    Require(calls == std::vector<std::string>{"engine", "engine", "engine"},
        "An unrelated call or a failed thread check stopped the host or swallowed engine shutdown.");

    calls.clear();
    events.Invoke([] { calls.emplace_back("last event"); });
    ExitGame();
    events.Invoke([] { calls.emplace_back("late event"); });
    ExitGame();
    Require(calls == std::vector<std::string>{"last event", "sdk", "engine", "native", "engine", "engine"},
        "Shutdown did not drain the host once and forward each engine call.");
    Require(returns == 6, "An engine call failed to return.");
}

}

bool f4forge::threading::IsGameThread()
{
    if (failThreadCheck) {
        throw std::runtime_error("Simulated game thread lookup failure.");
    }
    return std::this_thread::get_id() == gameThread;
}

int main()
{
    try {
        CheckExitSite();
        CheckEngineShutdown();
        std::cout << "Game exit hook and component shutdown passed\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
