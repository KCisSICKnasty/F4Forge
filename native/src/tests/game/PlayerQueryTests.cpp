#include "player_fixture.h"
#include "../../modules/player/query_routes.h"
#include <limits>

namespace fixture::player
{
const f4forge::ComponentRegistration queries(
    f4forge::game::MakeComponent<f4forge::player::RegisterQueries<Engine>>("player.queries"));

void CheckQueries(Fixture& test)
{
    test.Reject("player.get_difficulty");
    test.Reject("player.camera.get_current_state");
    Require(test.Value("player.get_handle").is_null(), "Invalid handle must be null.");
    Require(test.Value("player.camera.get_world_root").is_null(), "Missing world camera must be null.");

    Player player;
    Player::instance = &player;
    Player::handle = {0xFFFF0001};
    Require(test.Value("player.get_handle") == 0xFFFF0001u, "Player handle was truncated.");
    Require(test.Value("player.get_difficulty") == 6, "Incorrect difficulty.");
    Require(test.Value("player.is_god_mode") == false, "Wrong god mode.");
    Require(test.Value("player.is_immortal") == true, "Immortality must be independent.");

    WorldCamera root;
    Main::root = &root;
    const auto world = test.Value("player.camera.get_world_root");
    Require(world.at("nearPlane") == 1.25F && world.at("position").at("z") == 7, "Lost world camera data.");

    Camera camera;
    Camera::instance = &camera;
    const auto position = "player.camera.get_position";
    Require(test.Value(position, {{"addPlayerPosition", true}}).at("x") == 5.5F, "Missing player offset.");
    Require(test.Value(position, {{"addPlayerPosition", false}}).at("x") == 0, "Unexpected offset.");
    test.Reject(position, {{"addPlayerPosition", 1}});
    camera.hasPosition = false;
    Require(test.Value(position, {{"addPlayerPosition", true}}).is_null(), "Used failed position output.");

    const auto read = "player.camera.get_state";
    Require(test.Value(read, {{"state", 0}}).is_null(), "Empty slot must be null.");
    Require(test.Value("player.camera.get_current_state").is_null(), "Inactive camera must be null.");
    test.Reject("player.camera.get_rotation");
    test.Reject(read, {{"state", 13}});
    test.Reject(read, {{"state", -1}});
    test.Reject("player.camera.is_state", {{"state", 1.25}});
    camera.current = std::make_shared<State>(&camera, StateId{12});
    camera.states[12] = camera.current;
    Require(test.Value(read, {{"state", 12}}).at("active") == true, "Missing active flag.");
    Require(test.Value("player.camera.get_current_state") == 12, "Unexpected camera state.");
    Require(test.Value("player.camera.is_state", {{"state", 12}}) == true, "Wrong camera predicate.");
    Require(test.Value("player.camera.get_translation").at("y") == 2, "Wrong translation.");
    Require(test.Value("player.camera.get_rotation").at("w") == 0.5F, "Wrong quaternion.");
    camera.current->rotation.z = std::numeric_limits<float>::infinity();
    test.Reject("player.camera.get_rotation");
    camera.current->id.value = 13;
    test.Reject("player.camera.get_current_state");
    Engine::ready = false;
    test.Reject("player.camera.get_current_state");
    test.Reject("player.is_immortal");
}
}

int main()
{
    return fixture::Run(fixture::player::CheckQueries);
}
