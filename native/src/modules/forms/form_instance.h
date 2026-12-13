#pragma once

#include <RE/Fallout.h>
#include <functional>

namespace f4forge::forms {

using InstanceVisitor = std::function<void(RE::TBO_InstanceData&)>;

// The instance is a temporary clone. Do not queue or retain the borrowed
// reference, reassign object identity or unload the world from the visitor.
bool WithInstanceCopy(RE::TESBoundObject& object, const InstanceVisitor& visit);

}
