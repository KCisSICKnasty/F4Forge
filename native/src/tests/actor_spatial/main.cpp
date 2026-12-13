#include "../../modules/actors/spatial_routes.h"
#include "test_engine.h"
#include <iostream>

namespace {

using f4forge::DataValue;
using fixture::Engine;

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

    DataValue Call(const std::string& route, DataValue arguments)
    {
        if (!arguments.contains("formId")) {
            arguments["formId"] = 20;
        }
        if (!arguments.contains("session")) {
            arguments["session"] = generation;
        }
        const auto& serializer = channel.Serializer();
        const auto request = serializer.Serialize({{"method", "actors." + route}, {"arguments", arguments}});
        return serializer.Deserialize(channel.Call(request));
    }

    DataValue Value(const std::string& route, const DataValue& arguments = {})
    {
        const auto response = Call(route, arguments);
        Require(response.at("success") == true, route + " failed: " + response.dump());
        return response.at("value");
    }

    void Reject(const std::string& route, const DataValue& arguments = {})
    {
        Require(Call(route, arguments).at("success") == false, route + " accepted invalid input.");
    }

    void CheckSight()
    {
        Require(Value("get_heading") == 0.25, "Incorrect actor heading.");
        Require(Value("get_eye_heading") == 0.5, "Incorrect eye heading.");
        Require(Value("get_current_eye_level") == 12.5, "Incorrect eye level.");
        const auto angles = Value("get_eye_angles");
        Require(angles.at("heading") == 0.5 && angles.at("looking") == -0.25, "Lost eye angles.");
        const auto eyes = Value("get_eye_vector", {{"includeCameraOffset", true}});
        Require(eyes.at("origin").at("z") == 10 && eyes.at("direction").at("z") == -1, "Lost eye vector.");
        Require(Value("get_aim_vector").at("x") == 1, "Incorrect aim direction.");
        Require(Value("get_line_of_sight_position", {{"location", 4}}).at("z") == 4, "Wrong sample.");
        Reject("get_line_of_sight_position", {{"location", 5}});
        Reject("get_eye_vector", {{"includeCameraOffset", 1}});
        Engine::player->loaded = false;
        Reject("get_aim_vector");
        Reject("get_alpha");
        Reject("set_alpha", {{"alpha", 0.25}});
        Engine::player->loaded = true;
        Require(Value("get_alpha") == 1, "Failed alpha write changed state.");
    }

    void CheckChanges()
    {
        const DataValue point{{"x", 3}, {"y", 2}, {"z", 1}};
        DataValue test{{"point", point}, {"radius", 4}, {"expandRadius", true}, {"alwaysTestHeight", false}};
        Require(Value("is_at_point", test) == true, "Incorrect point or test flags.");
        test["radius"] = -1;
        Reject("is_at_point", test);

        auto& player = *Engine::player;
        Value("set_position", {{"position", point}, {"updateCharacterController", false}});
        Require(player.position.x == 3 && player.position.z == 1 && !player.controllerUpdated, "Lost position.");
        Value("set_starting_position");
        Require(player.startingPositionCalls == 1, "Starting position was not requested once.");
        Value("set_heading", {{"heading", -1.5}});
        Require(Value("get_heading") == -1.5, "Lost heading.");
        Require(Value("set_sneaking", {{"sneaking", true}}) == false && player.sneaking, "Lost sneaking result.");
        Value("set_alpha", {{"alpha", 0.5}});
        Value("set_refraction", {{"enabled", true}, {"power", 0.75}});
        Require(Value("get_alpha") == 0.5 && player.refracting && player.power == 0.75, "Lost visual settings.");
        Require(Value("get_3d_update_flag", {{"flag", 2048}}) == true, "Lost 3D update flag.");
        for (int flag : {0, 3, 4096}) {
            Reject("get_3d_update_flag", {{"flag", flag}});
        }
        Reject("set_heading", {{"heading", 1e100}});
        Reject("set_alpha", {{"alpha", 1.01}});
        Reject("set_position", {{"position", point}});
        Reject("set_refraction", {{"enabled", false}, {"power", "0"}});
        Reject("set_sneaking", {{"sneaking", 0}});
        Require(player.heading == -1.5 && player.alpha == 0.5 && player.refracting && player.sneaking,
            "A rejected command changed the actor.");
    }

    void CheckForms()
    {
        auto& player = *Engine::player;
        const auto body = Value("get_body_part_data");
        Require(body.at("session") == generation && body.at("formId") == 50, "Missing body part identity.");
        player.body.deleted = true;
        Require(Value("get_body_part_data").is_null(), "Deleted body part escaped.");
        player.mount.target = Engine::mount;
        player.lastMount.target = Engine::previous;
        Require(Value("get_mount").at("formId") == 21, "Wrong current mount.");
        Require(Value("get_last_ridden_mount").at("formId") == 22, "Wrong previous mount.");

        const std::string route = "set_last_ridden_mount";
        Reject(route);
        Reject(route, {{"mountFormId", 21}, {"mountSession", generation + 1}});
        Reject(route, {{"mountFormId", 20}, {"mountSession", generation}});
        Reject(route, {{"mountFormId", nullptr}, {"mountSession", generation}});
        Reject(route, {{"mountFormId", 99}, {"mountSession", generation}});
        Require(Value("get_last_ridden_mount").at("formId") == 22, "Rejected input changed mount.");
        Value(route, {{"mountFormId", 21}, {"mountSession", generation}});
        Require(Value("get_last_ridden_mount").at("formId") == 21, "Mount was not assigned.");
        Value(route, {{"mountFormId", nullptr}, {"mountSession", nullptr}});
        Require(Value("get_last_ridden_mount").is_null(), "Mount was not cleared.");
        Engine::mount->deleted = true;
        Require(Value("get_mount").is_null(), "Deleted mount escaped.");
        Reject(route, {{"mountFormId", 21}, {"mountSession", generation}});
        Reject("set_starting_position", {{"formId", 21}});
        onGameThread = false;
        Reject("set_starting_position");
        onGameThread = true;
        session.Reset();
        Reject("set_starting_position");
        Require(player.startingPositionCalls == 1, "Invalid actor or thread reached the engine.");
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
            f4forge::actors::spatial::RegisterRoutes<Engine>(routes, fixture.session);
            Require(fixture.channel.RegisteredMethods().size() == 20, "Incomplete spatial routes.");
            fixture.CheckSight();
            fixture.CheckChanges();
            fixture.CheckForms();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Spatial routes survived shutdown.");
        std::cout << "Actor spatial queries, commands and handle validation passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
