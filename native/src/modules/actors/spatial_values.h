#pragma once

#include "../forms/arguments.h"
#include <cmath>
#include <limits>
#include <stdexcept>

namespace f4forge::actors::spatial {

inline float ReadNumber(const DataValue& arguments, const char* name)
{
    const auto& value = arguments.at(name);
    if (!value.is_number()) {
        throw std::invalid_argument(std::string(name) + " must be a number.");
    }
    const auto number = value.get<double>();
    if (!std::isfinite(number) || std::abs(number) > (std::numeric_limits<float>::max)()) {
        throw std::invalid_argument(std::string(name) + " must be a finite float.");
    }
    return static_cast<float>(number);
}

inline bool ReadBoolean(const DataValue& arguments, const char* name)
{
    const auto& value = arguments.at(name);
    if (!value.is_boolean()) {
        throw std::invalid_argument(std::string(name) + " must be a boolean.");
    }
    return value.get<bool>();
}

template<class Point>
Point ReadPoint(const DataValue& value)
{
    return Point{ReadNumber(value, "x"), ReadNumber(value, "y"), ReadNumber(value, "z")};
}

inline float CheckedResult(float value)
{
    if (!std::isfinite(value)) {
        throw std::runtime_error("The engine returned a non-finite actor coordinate or angle.");
    }
    return value;
}

template<class Point>
DataValue CopyPoint(const Point& point)
{
    return {{"x", CheckedResult(point.x)}, {"y", CheckedResult(point.y)}, {"z", CheckedResult(point.z)}};
}

inline std::uint32_t ReadUpdateFlag(const DataValue& arguments)
{
    constexpr auto highestFlag = 1u << 11;
    const auto flag = forms::ReadUnsigned(arguments.at("flag"), "flag", highestFlag);
    if (flag == 0 || (flag & (flag - 1)) != 0) {
        throw std::invalid_argument("Expected one 3D update flag.");
    }
    return static_cast<std::uint32_t>(flag);
}

}
