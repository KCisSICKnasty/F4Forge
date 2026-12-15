#include "player_route.h"
#include "../forms/form_routes.h"

namespace f4forge::player {
namespace {

const forms::FormComponent component("player.identity", [](RouteSet& routes) {
    RegisterPlayer(routes, forms::World(), [] {
        return forms::Describe(RE::PlayerCharacter::GetSingleton());
    });
});

}
}
