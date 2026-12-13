#include "awards_routes.h"
#include <RE/B/BSAwardsSystemUtility.h>

namespace f4forge::game::awards
{
const ComponentRegistration component(MakeComponent<Register<RE::BSAwardsSystemUtility>>("game.awards"));
}
