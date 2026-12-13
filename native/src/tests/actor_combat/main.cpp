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

    void CheckCombat()
    {
        auto& actor = *Engine::npc;
        Require(Value("uses_attack_percents") == true, "Lost attack percentage override.");
        Require(Value("get_power_attack_percent", {{"attackTypeCode", -3}}) == 255, "Lost byte result.");
        Reject("get_power_attack_percent", {{"attackTypeCode", 2147483648u}});
        Reject("set_been_attacked", {{"attacked", 1}});
        Require(Value("set_been_attacked", {{"attacked", true}}) == true, "Lost attacked flag.");
        actor.active = false;
        Reject("clear_attack_states");
        Reject("exit_cover");
        Reject("stop_combat");
        Reject("start_power_attack_cooldown");
        Require(!actor.cleared && actor.inCover && actor.inCombat && !actor.cooldownRequested, "Inactive call.");
        actor.active = true;
        Value("clear_attack_states");
        Value("exit_cover");
        Require(actor.cleared && !actor.inCover, "Combat command was skipped.");
        Require(Value("stop_combat") == true && !actor.inCombat, "Combat did not stop.");
        Require(Value("start_power_attack_cooldown") == false && actor.cooldownRequested, "Lost cooldown result.");
    }

    void CheckLifeState()
    {
        auto& actor = *Engine::npc;
        actor.lifeState = 9;
        Reject("get_life_state");
        actor.lifeState = 0;
        Reject("set_life_state", {{"expected", 0}, {"state", 2}});
        Reject("set_life_state", {{"expected", 0}, {"state", 256}});
        Reject("set_life_state", {{"expected", 3}, {"state", 0}});
        actor.player = true;
        Reject("set_life_state", {{"expected", 0}, {"state", 3}});
        actor.player = false;
        for (const auto state : {3, 6}) {
            Require(Value("set_life_state", {{"expected", 0}, {"state", state}}) == state, "Transition failed.");
            Reject("set_life_state", {{"expected", 0}, {"state", 6}});
            Require(Value("get_life_state") == state, "Stale change reached the engine.");
            Require(Value("set_life_state", {{"expected", state}, {"state", 0}}) == 0, "Restore failed.");
        }
    }

    void CheckDeath()
    {
        auto& actor = *Engine::npc;
        DataValue request{{"attackerFormId", 21}, {"attackerSession", generation},
            {"damage", 2.5}, {"sendEvent", false}, {"ragdollInstant", true}};
        const DataValue restore{{"resetInventory", false}, {"attach3D", true}};
        Reject("resurrect", restore);
        Reject("handle_health_damage", request);
        actor.protectedNpc = true;
        Reject("request_death", request);
        actor.protectedNpc = false;
        actor.player = true;
        Reject("request_death", request);
        actor.player = false;
        actor.lifeState = 1;
        Reject("request_death", request);
        Reject("resurrect", restore);
        actor.lifeState = 0;
        auto invalid = request;
        invalid["attackerSession"] = generation + 1;
        Reject("request_death", invalid);
        invalid["attackerSession"] = nullptr;
        Reject("request_death", invalid);
        invalid = request;
        invalid["attackerFormId"] = 99;
        Reject("request_death", invalid);
        invalid = request;
        invalid["damage"] = -1;
        Reject("request_death", invalid);
        invalid["damage"] = 1e100;
        Reject("request_death", invalid);
        invalid = request;
        invalid["sendEvent"] = 1;
        Reject("request_death", invalid);
        Require(actor.requests == 0, "Invalid request reached the engine.");

        const auto pending = Value("request_death", request);
        Require(pending.at("queued") && pending.at("lifeState") == 0, "Premature death reported.");
        Require(actor.source == Engine::attacker.get() && actor.damage == 2.5f, "Lost damage context.");
        Require(!actor.sendEvent && actor.instant, "Lost queue options.");
        Reject("request_death", request);
        Require(actor.requests == 1, "Duplicate request reached the queue.");
        actor.queued = false;
        actor.lifeState = 2;
        Reject("resurrect", {{"resetInventory", true}, {"attach3D", 1}});
        Require(Value("resurrect", restore) == 0 && !actor.resetInventory && actor.attached, "Resurrection failed.");

        actor.health = 0;
        request["attackerFormId"] = nullptr;
        request["attackerSession"] = nullptr;
        const auto complete = Value("handle_health_damage", request);
        Require(complete.at("queued") == false && complete.at("lifeState") == 2, "Lost immediate death.");
        Require(!actor.source && actor.requests == 2, "Unexpected death source or count.");
        onGameThread = false;
        Reject("get_life_state");
        onGameThread = true;
        session.Reset();
        Reject("resurrect", restore);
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
            f4forge::actors::combat::RegisterRoutes<Engine>(routes, fixture.session);
            Require(fixture.channel.RegisteredMethods().size() == 12, "Incomplete combat routes.");
            fixture.CheckCombat();
            fixture.CheckLifeState();
            fixture.CheckDeath();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Combat routes survived shutdown.");
        std::cout << "Combat and life state tests passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
