#pragma once

#include "game_exit.h"
#include <cstdint>
#include <string_view>

namespace f4forge::game_exit {

using Shutdown = void (*)();
using Report = void (*)(std::string_view) noexcept;

std::uintptr_t VerifyExitSite(std::uintptr_t entry, std::uintptr_t loop, std::uintptr_t shutdown);
void InstallHook(Shutdown target, std::uintptr_t returnAddress, Components& components, Report report);

}
