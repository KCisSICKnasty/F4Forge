#include "hook.h"
#include "../diagnostics/store.h"
#include "../threading/game_thread.h"
#include "components.h"
#include <MinHook.h>
#include <intrin.h>
#include <atomic>
#include <cstring>

namespace f4forge::game_exit {
namespace {

std::atomic<Shutdown> original = nullptr;
std::atomic<Components*> activeHost = nullptr;
std::uintptr_t exitReturnAddress = 0;
Report reportExit = nullptr;

bool Calls(std::uintptr_t instruction, std::uintptr_t destination)
{
    const auto* bytes = reinterpret_cast<const std::uint8_t*>(instruction);
    if (bytes[0] != 0xE8) {
        return false;
    }
    std::int32_t displacement = 0;
    std::memcpy(&displacement, bytes + 1, sizeof(displacement));
    return instruction + 5 + displacement == destination;
}

void StopHost() noexcept
{
    try {
        if (!threading::IsGameThread()) {
            reportExit("Skipped shutdown outside the game thread.");
            return;
        }
    } catch (...) {
        reportExit("Could not identify the game thread during shutdown.");
        return;
    }

    // Claim the host before running callbacks. Never hold a lock or a game event
    // lease here, since Stop drains those leases and can reenter native code.
    if (auto* host = activeHost.exchange(nullptr)) {
        reportExit("Stopping components on game exit.");
        host->Stop();
        reportExit("Components stopped before engine shutdown.");
    }
}

__declspec(noinline) void OnShutdown() noexcept
{
    const auto shutdown = original.load(std::memory_order_acquire);
    if (reinterpret_cast<std::uintptr_t>(_ReturnAddress()) == exitReturnAddress && activeHost.load() != nullptr) {
        StopHost();
    }
    shutdown();
}

void Check(MH_STATUS status, const char* operation)
{
    if (status != MH_OK) {
        throw std::runtime_error(std::string(operation) + ": " + MH_StatusToString(status));
    }
}

}

std::uintptr_t VerifyExitSite(std::uintptr_t entry, std::uintptr_t loop, std::uintptr_t shutdown)
{
    // On successful startup the outer loop returns directly to the shutdown
    // call. Returning to the main menu stays inside the loop.
    constexpr std::size_t loopCallOffset = 0x1B;
    constexpr std::size_t callSize = 5;
    constexpr std::uint8_t prologue[] = {0x40, 0x56, 0x57, 0x41, 0x55, 0x48, 0x83, 0xEC, 0x40};
    diagnostics::CheckReadable(entry, loopCallOffset + 2 * callSize);
    diagnostics::CheckReadable(shutdown, sizeof(prologue));

    const auto loopCall = entry + loopCallOffset;
    const auto shutdownCall = loopCall + callSize;
    if (!Calls(loopCall, loop) || !Calls(shutdownCall, shutdown)) {
        throw std::runtime_error("Unexpected game loop or shutdown call site.");
    }
    if (std::memcmp(reinterpret_cast<const void*>(shutdown), prologue, sizeof(prologue)) != 0) {
        throw std::runtime_error("Unexpected or already modified engine shutdown entry point.");
    }
    return shutdownCall + callSize;
}

void InstallHook(Shutdown target, std::uintptr_t returnAddress, Components& components, Report report)
{
    const auto initialized = MH_Initialize();
    if (initialized != MH_ERROR_ALREADY_INITIALIZED) {
        Check(initialized, "Initialize game exit hook");
    }

    auto* address = reinterpret_cast<void*>(target);
    void* trampoline = nullptr;
    Check(MH_CreateHook(address, reinterpret_cast<void*>(&OnShutdown), &trampoline), "Create game exit hook");

    // Publish all callback state before enabling. F4SE keeps the plugin loaded,
    // so the trampoline remains valid through the engine's own teardown.
    exitReturnAddress = returnAddress;
    reportExit = report;
    activeHost.store(&components);
    original.store(reinterpret_cast<Shutdown>(trampoline), std::memory_order_release);
    const auto enabled = MH_EnableHook(address);
    if (enabled != MH_OK) {
        activeHost.store(nullptr);
        Check(MH_RemoveHook(address), "Roll back game exit hook");
        Check(enabled, "Enable game exit hook");
    }
}

}
