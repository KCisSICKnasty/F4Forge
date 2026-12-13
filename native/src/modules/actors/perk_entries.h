#pragma once

#include "channel.h"

namespace RE {
class Actor;
}

namespace f4forge::actors::progression {

DataValue ReadPerkEntries(RE::Actor& actor, std::uint8_t entryPoint, std::uint64_t generation);

}
