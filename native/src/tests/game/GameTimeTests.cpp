#include "fixture.h"
#include "../../modules/game/time_routes.h"

namespace
{
using fixture::Require;

struct AiTimer
{
    static inline float time = 12.5F;

    static float fTimer()
    {
        return time;
    }
};

struct Timer
{
    static inline Timer* instance = nullptr;
    float current = 1.0F;
    float target = 0.5F;

    static Timer* GetSingleton()
    {
        return instance;
    }

    static float QGlobalTimeMultiplier()
    {
        return instance->current;
    }

    static float QGlobalTimeMultiplierTarget()
    {
        return instance->target;
    }

    void SetGlobalTimeMultiplier(float multiplier, bool immediate)
    {
        target = multiplier;
        if (immediate)
        {
            current = multiplier;
        }
    }
};

struct Calendar
{
    static inline Calendar* instance = nullptr;

    static Calendar* GetSingleton()
    {
        return instance;
    }

    float GetHoursPassed() const
    {
        return 42.25F;
    }

    std::uint32_t GetMonth() const
    {
        return 0;
    }
};

const f4forge::ComponentRegistration component(
    f4forge::game::MakeComponent<f4forge::game::time::Register<AiTimer, Timer, Calendar>>("game.time"));

void CheckTime(fixture::Fixture& test)
{
    const auto set = "game.time.set_global_multiplier";
    test.Reject(set, {{"multiplier", 1}, {"immediate", false}});
    test.Reject("game.time.get_hours_passed");
    test.Reject("game.time.get_month");

    Timer timer;
    Timer::instance = &timer;
    Calendar calendar;
    Calendar::instance = &calendar;
    Require(test.Value("game.time.get_hours_passed") == 42.25F, "Lost fractional hours.");
    Require(test.Value("game.time.get_month") == 0, "January must stay zero.");
    Require(test.Value("game.time.get_ai_timer") == 12.5F, "Wrong AI timer.");
    AiTimer::time = std::numeric_limits<float>::infinity();
    test.Reject("game.time.get_ai_timer");

    Require(test.Value("game.time.get_global_multiplier") == 1, "Wrong current value.");
    Require(test.Value("game.time.get_global_multiplier_target") == 0.5F, "Wrong target.");
    test.Reject(set, {{"multiplier", -1}, {"immediate", true}});
    test.Reject(set, {{"multiplier", 1e100}, {"immediate", true}});
    test.Reject(set, {{"multiplier", "1"}, {"immediate", true}});
    test.Reject(set, {{"multiplier", 2}, {"immediate", 1}});
    Require(timer.current == 1 && timer.target == 0.5F, "Invalid input changed the timer.");

    test.Value(set, {{"multiplier", 0.25F}, {"immediate", false}});
    Require(timer.current == 1 && timer.target == 0.25F, "Lost deferred mode.");
    test.Value(set, {{"multiplier", 0}, {"immediate", true}});
    Require(timer.current == 0 && timer.target == 0, "Lost immediate mode or zero.");
}
}

int main()
{
    return fixture::Run(CheckTime);
}
