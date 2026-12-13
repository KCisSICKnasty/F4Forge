#include "test_engine.h"
#include <iostream>

namespace {

using fixture::Engine;
using f4forge::DataValue;

void Require(bool condition, const std::string& message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

class Fixture {
public:
    Fixture()
    {
        session.Ready(true);
        generation = session.Require();
    }

    DataValue Call(const std::string& route, DataValue input)
    {
        input["formId"] = 20;
        input["session"] = generation;
        const auto& serializer = channel.Serializer();
        const auto request = serializer.Serialize({{"method", "actors." + route}, {"arguments", input}});
        return serializer.Deserialize(channel.Call(request));
    }

    DataValue Value(const std::string& route, const DataValue& input = {})
    {
        const auto response = Call(route, input);
        Require(response.at("success") == true, route + " failed: " + response.dump());
        return response.at("value");
    }

    void Reject(const std::string& route, const DataValue& input = {})
    {
        Require(Call(route, input).at("success") == false, route + " accepted invalid arguments.");
    }

    void CheckCollision()
    {
        auto& actor = *Engine::npc;
        Require(Value("get_collision_filter").is_null(), "Unexpected filter without a controller.");
        Require(Value("get_controller_flags").is_null(), "Unexpected flags without a controller.");
        Require(Value("get_current_collision_group") == 42, "Lost the independent engine group.");
        Reject("update_controller_simulation_settings");
        actor.controller = std::make_shared<fixture::Controller>();
        Require(Value("get_collision_filter").at("raw") == UINT32_MAX, "Filter was truncated.");
        Require(Value("get_controller_flags") == 0, "Lost zero flags.");

        DataValue point{{"x", 2}, {"y", 1}, {"z", -3}};
        DataValue input{{"impactLocation", point}, {"movementDirection", point}};
        const auto bone = Value("get_closest_bone", input);
        actor.root->name.clear();
        actor.root->translation.x = 0;
        Require(bone.at("name") == "Head" && bone.at("worldPosition").at("x") == 10, "Bone was not copied.");
        actor.root.reset();
        Reject("get_closest_bone", input);
        actor.root = std::make_shared<fixture::Node>();
        actor.replaceRoot = true;
        Reject("get_closest_bone", input);
        actor.replaceRoot = false;
        input["movementDirection"]["z"] = 1;
        Require(Value("get_closest_bone", input).is_null(), "Missing bone was not null.");
        input["movementDirection"] = {{"x", 0}, {"y", 0}, {"z", 0}};
        Reject("get_closest_bone", input);
        input["movementDirection"]["z"] = 1e30;
        Reject("get_closest_bone", input);
        input["movementDirection"] = point;
        input["impactLocation"]["x"] = true;
        Reject("get_closest_bone", input);
    }

    void CheckMovement()
    {
        auto& actor = *Engine::npc;
        actor.movement = false;
        Reject("set_avoidance_disabled", {{"disabled", true}});
        Reject("update_motion_driven_state");
        actor.movement = true;
        Reject("set_avoidance_disabled", {{"disabled", 1}});
        Require(!actor.disabled && !actor.graphDriven, "Invalid arguments reached the engine.");
        Require(Value("set_avoidance_disabled", {{"disabled", true}}) == 1 && actor.disabled, "Lost avoidance.");
        Require(Value("get_motion_state").at("graphDriven") == false, "Unexpected initial motion.");
        Require(Value("update_motion_driven_state").at("graphDriven") == true, "Lost new motion.");

        const DataValue move{{"x", 4}, {"y", 5}, {"z", 6}};
        const DataValue angle{{"x", 1}, {"y", 2}, {"z", 3}};
        DataValue input{{"deltaSeconds", 0.5}, {"moveDelta", move}, {"angleDelta", angle}};
        actor.player = true;
        Reject("modify_movement_data", input);
        actor.player = false;
        const auto adjusted = Value("modify_movement_data", input);
        Require(adjusted.at("moveDelta").at("x") == 2 && adjusted.at("angleDelta").at("z") == 3.5,
            "The time step or the two adjusted vectors were lost.");
        input["deltaSeconds"] = 0;
        Reject("modify_movement_data", input);
        input["deltaSeconds"] = 2;
        input["moveDelta"]["x"] = 1e100;
        Reject("modify_movement_data", input);
        Require(actor.adjustments == 1, "Malformed movement reached the engine.");
        input["moveDelta"]["x"] = 3e38;
        Reject("modify_movement_data", input);
        Require(actor.adjustments == 2, "Non-finite output was not tested.");
    }

    void CheckUpdates()
    {
        auto& actor = *Engine::npc;
        Require(Value("update_controller_simulation_settings") == 1, "Simulation flags were lost.");
        Require(Value("update_fade_settings") == 3, "Fade flags were lost.");
        Reject("update_combat_controller_settings");
        actor.inCombat = true;
        Require(Value("update_combat_controller_settings") == 7, "Combat flags were lost.");
        actor.replaceController = true;
        Reject("update_fade_settings");
        Require(Value("get_controller_flags") == 0, "Old flags leaked to a replacement controller.");
        Require(Value("update_3d_position").at("y") == 8, "Lost scene translation.");
        actor.replaceRoot = true;
        Reject("update_3d_position");
        actor.active = false;
        Reject("update_alpha");
        Require(actor.alpha == 1, "Inactive NPC was modified.");
        actor.active = true;
        Require(Value("update_alpha") == 0.25, "Lost effective alpha.");
        onGameThread = false;
        Reject("get_collision_filter");
        onGameThread = true;
        session.Reset();
        Reject("get_controller_flags");
    }

    f4forge::Channel channel;
    bool onGameThread = true;
    f4forge::forms::Session session{[this] { return onGameThread; }};
    std::uint64_t generation = 0;
};

}

int main()
{
    try {
        Fixture fixture;
        {
            f4forge::forms::RouteSet routes(fixture.channel);
            f4forge::actors::movement::RegisterRoutes<Engine>(routes, fixture.session);
            Require(fixture.channel.RegisteredMethods().size() == 13, "Incomplete movement routes.");
            fixture.CheckCollision();
            fixture.CheckMovement();
            fixture.CheckUpdates();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Movement routes survived shutdown.");
        std::cout << "Movement and controller tests passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
