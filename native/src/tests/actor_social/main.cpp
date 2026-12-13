#include "../../modules/actors/social_routes.h"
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
        input["formId"] = subject;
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

    void CheckFactions()
    {
        DataValue query{{"factionFormId", 42}, {"factionSession", generation}};
        Require(Value("get_crime_tracking_faction").is_null(), "Expected no tracking faction.");
        Engine::player->faction = &Engine::faction;
        Require(Value("is_in_faction", query) == true, "Lost faction membership.");
        const auto tracking = Value("get_crime_tracking_faction");
        Require(tracking.at("type") == "FACT" && tracking.at("session") == generation, "Invalid faction.");
        Engine::player->style = &Engine::style;
        Require(Value("get_combat_style").at("type") == "CSTY", "Incorrect combat style.");
        Engine::style.deleted = true;
        Require(Value("get_combat_style").is_null(), "Deleted combat style escaped.");

        query["factionFormId"] = 21;
        Reject("get_crime_gold", query);
        query["factionFormId"] = 42;
        query["factionSession"] = generation + 1;
        Reject("is_in_faction", query);
    }

    void CheckCrime()
    {
        auto& player = *Engine::player;
        DataValue input{{"factionFormId", 42}, {"factionSession", generation}, {"violent", true}};
        input["amount"] = UINT32_MAX;
        Value("set_crime_gold", input);
        Require(Value("get_crime_gold", input) == UINT32_MAX && player.violent, "Truncated balance.");
        input["amount"] = -1;
        Reject("set_crime_gold", input);
        input["amount"] = UINT64_MAX;
        Reject("set_crime_gold", input);
        Reject("remove_crime_gold", input);
        input["delta"] = UINT32_MAX;
        Reject("modify_crime_gold", input);
        input["delta"] = -2147483649LL;
        Reject("modify_crime_gold", input);
        input["delta"] = 1.5;
        Reject("modify_crime_gold", input);
        input["delta"] = INT32_MIN;
        input["violent"] = false;
        Require(Value("modify_crime_gold", input) == UINT32_MAX, "Truncated modification result.");
        Require(player.lastChange == INT32_MIN && !player.violent, "Incorrect signed change.");
        input["amount"] = -5;
        Value("remove_crime_gold", input);
        Require(player.lastChange == -5, "Changed signed removal.");

        DataValue alarm{{"propertyFormId", 21}, {"propertySession", generation},
            {"ownerFormId", 42}, {"ownerSession", generation}, {"crime", -1}};
        Value("raise_trespass_alarm", alarm);
        Require(player.lastChange == -1, "Lost crime argument.");
        alarm["ownerSession"] = generation + 1;
        Reject("raise_trespass_alarm", alarm);
        alarm["ownerSession"] = generation;
        alarm["ownerFormId"] = 21;
        Reject("raise_trespass_alarm", alarm);

        input["removeItems"] = false;
        input["realJail"] = true;
        input["moveToMarker"] = true;
        input["removeStolenItems"] = false;
        subject = 21;
        Reject("send_to_prison", input);
        Reject("pay_fine", input);
        Reject("serve_prison_time");
        subject = 20;
        Reject("serve_prison_time");
        Value("send_to_prison", input);
        Value("serve_prison_time");
        Value("pay_fine", input);
        Require(player.jailed && player.served && player.paid, "Incorrect prison or fine options.");
    }

    void CheckPerception()
    {
        DataValue target{{"targetFormId", 21}, {"targetSession", generation}};
        Require(Value("is_hostile_to", target) == true, "Lost hostility.");
        Require(Value("is_valid_target", target) == true, "Lost valid reference.");
        Require(Value("shares_combat_group", target) == false, "Two missing groups matched.");
        int group = 0;
        Engine::player->group = &group;
        Require(Value("has_combat_group") == true, "Missing combat group.");
        Require(Value("shares_combat_group", target) == false, "Unexpected group match.");
        Engine::npc->group = &group;
        Require(Value("shares_combat_group", target) == true, "Lost shared group.");
        Engine::player->group = nullptr;
        Engine::npc->group = nullptr;

        target["forceLineOfSight"] = true;
        target["time"] = -0.1;
        Reject("force_detection", target);
        target["time"] = 0.5;
        Value("force_detection", target);
        Require(Engine::player->detectionTime == 0.5f, "Incorrect detection time.");
        const auto result = Value("calculate_detection", target);
        Require(result.at("visualLevel") == -1000 && result.at("soundLevel") == 8, "Incorrect levels.");
        Require(result.at("typeCode") == 2 && result.at("detectedLocation").at("y") == -2, "Lost location.");
        Require(result.at("hasOmnidirectionalLineOfSight") == true, "Lost line of sight.");
        Engine::npc->active = false;
        Reject("calculate_detection", target);
        Reject("force_detection", target);
        target["targetFormId"] = 20;
        Reject("is_hostile_to", target);
        target["targetFormId"] = 21;
        target["targetSession"] = generation + 1;
        Reject("shares_combat_group", target);
        onGameThread = false;
        Reject("has_combat_group");
        onGameThread = true;
        session.Reset();
        Reject("has_combat_group");
    }

    std::uint32_t subject = 20;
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
            f4forge::actors::social::RegisterRoutes<Engine>(routes, fixture.session);
            Require(fixture.channel.RegisteredMethods().size() == 17, "Incomplete social routes.");
            fixture.CheckFactions();
            fixture.CheckCrime();
            fixture.CheckPerception();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Progression routes survived shutdown.");
        std::cout << "Faction, crime and perception tests passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
