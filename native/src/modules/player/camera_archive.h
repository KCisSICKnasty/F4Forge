#pragma once

#include <RE/C/CameraStates.h>

namespace RE
{
class BGSSaveFormBuffer;
class BGSLoadFormBuffer;
}

namespace f4forge::player
{
// Use only within the matching native engine callback. The buffer stays
// borrowed for this call and must never enter a channel or a queued task.
void SaveCameraState(RE::CameraState id, RE::BGSSaveFormBuffer& buffer);
void LoadCameraState(RE::CameraState id, RE::BGSLoadFormBuffer& buffer);
void RevertCameraState(RE::CameraState id, RE::BGSLoadFormBuffer& buffer);
}
