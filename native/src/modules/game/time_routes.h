#pragma once

#include "routes.h"
#include <cmath>
#include <limits>

namespace f4forge::game::time
{
inline float CheckedTime(float value)
{
    if (!std::isfinite(value))
    {
        throw std::runtime_error("The engine returned a non-finite time value.");
    }
    return value;
}

template<class Calendar>
const Calendar& RequireCalendar()
{
    const auto* calendar = Calendar::GetSingleton();
    if (!calendar)
    {
        throw std::runtime_error("The game calendar is unavailable.");
    }
    return *calendar;
}

template<class AiTimer, class Timer, class Calendar>
void Register(Routes& routes)
{
    routes.Add("game.time.get_ai_timer", [](const DataValue&) {
        return CheckedTime(AiTimer::fTimer());
    });
    routes.Add("game.time.get_global_multiplier", [](const DataValue&) {
        return CheckedTime(Timer::QGlobalTimeMultiplier());
    });
    routes.Add("game.time.get_global_multiplier_target", [](const DataValue&) {
        return CheckedTime(Timer::QGlobalTimeMultiplierTarget());
    });
    routes.Add("game.time.set_global_multiplier", [](const DataValue& input) {
        const auto& value = input.at("multiplier");
        if (!value.is_number())
        {
            throw std::invalid_argument("The time multiplier must be a number.");
        }
        const auto multiplier = value.get<double>();
        if (!std::isfinite(multiplier) || multiplier < 0 || multiplier > (std::numeric_limits<float>::max)())
        {
            throw std::invalid_argument("The time multiplier must be a finite, nonnegative float.");
        }
        const auto immediate = input.at("immediate").get<bool>();
        auto* timer = Timer::GetSingleton();
        if (!timer)
        {
            throw std::runtime_error("The game timer is unavailable.");
        }
        timer->SetGlobalTimeMultiplier(static_cast<float>(multiplier), immediate);
        return true;
    });
    routes.Add("game.time.get_hours_passed", [](const DataValue&) {
        return CheckedTime(RequireCalendar<Calendar>().GetHoursPassed());
    });
    routes.Add("game.time.get_month", [](const DataValue&) {
        return RequireCalendar<Calendar>().GetMonth();
    });
}
}
