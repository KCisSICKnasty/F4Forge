#pragma once

namespace f4forge {
class Components;

namespace game_exit {

// Arm only after the entire host has started. Startup rollback belongs to Components.
void Install(Components& components) noexcept;

}
}
