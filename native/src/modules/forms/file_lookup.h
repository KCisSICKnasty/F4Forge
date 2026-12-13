#pragma once

#include "arguments.h"
#include <stdexcept>
#include <string>

namespace f4forge::forms {

inline std::string GameFileName(const DataValue& arguments)
{
    auto plugin = arguments.at("plugin").get<std::string>();
    if (plugin.find_first_not_of(" \t") == std::string::npos || plugin.size() > 260
        || plugin.find_first_of("/\\\r\n:") != std::string::npos || plugin.find('\0') != std::string::npos) {
        throw std::invalid_argument("A game plugin filename is required.");
    }
    return plugin;
}

template<class DataHandler>
auto LoadedFile(DataHandler& data, const DataValue& arguments)
{
    const auto light = arguments.at("light").get<bool>();
    // FE selects the light table and FF is reserved for generated forms.
    const auto index = ReadUnsigned(arguments.at("index"), "index", light ? 0xfff : 0xfd);
    if (light) {
        return data.LookupLoadedLightModByIndex(static_cast<std::uint16_t>(index));
    }
    return data.LookupLoadedModByIndex(static_cast<std::uint8_t>(index));
}

}
