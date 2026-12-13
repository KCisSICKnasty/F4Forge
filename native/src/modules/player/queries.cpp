#include "engine.h"
#include "query_routes.h"

namespace f4forge::player
{
const ComponentRegistration queries(game::MakeComponent<RegisterQueries<Engine>>("player.queries"));
}
