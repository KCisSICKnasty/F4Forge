#include "hook.h"
#include "../diagnostics/store.h"
#include <F4SE/Version.h>
#include <REL/ID.h>
#include <REX/REX.h>

namespace f4forge::game_exit {
namespace {

void ReportExit(std::string_view message) noexcept
{
    try {
        REX::INFO("F4Forge: {}", message);
    } catch (...) {
        // Logging must never prevent the engine from completing shutdown.
    }
}

}

void Install(Components& components) noexcept
{
    try {
        diagnostics::CheckAndInstall("game.exit", "function", [&] {
            // CommonLib has no typed shutdown entry point. Only use the verified ABI.
            if (REX::FModule::GetExecutingModule().GetFileVersion() != F4SE::RUNTIME_1_11_240) {
                throw std::runtime_error("Automatic shutdown is only verified for Fallout 4 1.11.240.");
            }

            const auto entry = REL::ID(4812562).address();
            const auto loop = REL::ID(4484191).address();
            const auto shutdown = REL::ID(2228909).address();
            diagnostics::CheckCode(entry);
            diagnostics::CheckCode(loop);
            diagnostics::CheckCode(shutdown);
            const auto returnAddress = VerifyExitSite(entry, loop, shutdown);
            InstallHook(reinterpret_cast<Shutdown>(shutdown), returnAddress, components, ReportExit);
        });
        ReportExit("Game exit hook installed.");
    } catch (...) {
        // CheckAndInstall reports the specific failure through the diagnostics sink.
        ReportExit("Could not confirm game exit hook installation. See game.exit diagnostics.");
    }
}

}
