#include "time_routes.h"
#include <RE/A/AITimer.h>
#include <RE/B/BSTimer.h>
#include <RE/C/Calendar.h>

namespace f4forge::game::time
{
const ComponentRegistration component(MakeComponent<Register<RE::AITimer, RE::BSTimer, RE::Calendar>>("game.time"));
}
