#include "../../modules/actors/progression_routes.h"
#include "test_engine.h"
#include <iostream>

namespace {

using fixture::Engine;
using f4forge::DataValue;
using f4forge::actors::progression::PerkEntryList;

void Require(bool condition, const std::string& message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

void CheckVisitorFailures()
{
    RE::BGSPerkEntry entry;
    RE::PerkEntryVisitor visitor;
    Require(visitor.Visit(&entry) == 1, "Visitor did not continue.");
    bool rejected = false;
    try {
        PerkEntryList(visitor).Snapshot(2);
    } catch (const std::runtime_error&) {
        rejected = true;
    }
    Require(rejected, "Unresolved entry was silently dropped.");

    Require(visitor.Visit(nullptr) == 0, "Invalid entry did not stop enumeration.");
    rejected = false;
    try {
        const PerkEntryList invalid(visitor);
    } catch (const std::runtime_error&) {
        rejected = true;
    }
    Require(rejected, "A failed visit yielded a partial collection.");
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

    void CheckPerks()
    {
        DataValue perk{{"perkFormId", 1}, {"perkSession", generation}, {"rank", 255}};
        Value("add_perk", perk);
        Require(Value("get_perk_rank", perk) == 255, "Perk rank changed in transit.");
        perk["rank"] = 256;
        Reject("add_perk", perk);
        perk["perkSession"] = generation + 1;
        Reject("remove_perk", perk);
        Require(Engine::player.rank == 255, "Invalid perk command changed the rank.");
        perk["perkSession"] = generation;
        Value("remove_perk", perk);
        Require(Value("get_perk_rank", perk) == 0, "Removal did not reach the actor.");
        perk["perkFormId"] = 2;
        Reject("get_perk_rank", perk);

        Value("apply_perks_from_base");
        Require(Engine::player.applications == 1, "Base perks were not applied exactly once.");
        Require(Value("has_perk_entries", {{"entryPoint", 157}}) == true, "Lost last entry point.");
        Require(Value("get_perk_entries", {{"entryPoint", 0}}).empty(), "Expected an empty array.");
        const auto entries = Value("get_perk_entries", {{"entryPoint", 157}});
        Require(entries.size() == 3 && entries[0] == entries[2], "Lost duplicate perk entries.");
        Require(entries[0].at("index") == 1 && entries[1].at("index") == 0, "Visit order changed.");
        Require(entries[0].at("session") == generation && entries[0].at("perkFormId") == 1, "Lost owner.");
        Reject("get_perk_entries", {{"entryPoint", 158}});
        Reject("has_perk_entries", {{"entryPoint", -1}});
    }

    void CheckCasting()
    {
        Require(Value("can_use_idle", {{"idleFormId", 2}, {"idleSession", generation}}) == true, "Lost idle.");
        DataValue request{{"itemFormId", 3}, {"itemSession", generation}, {"dualCast", false}};
        const auto allowed = Value("check_cast", request);
        Require(allowed.at("canCast") == true && allowed.at("reasonCode").is_null(), "Leaked success reason.");
        request["dualCast"] = true;
        const auto blocked = Value("check_cast", request);
        Require(blocked.at("canCast") == false && blocked.at("reasonCode") == 17, "Missing cast reason.");
        Engine::player.reportFailure = false;
        Require(Value("check_cast", request).at("reasonCode").is_null(), "Fabricated a cast reason.");
        request["dualCast"] = 1;
        Reject("check_cast", request);
    }

    void CheckValues()
    {
        auto& player = Engine::player;
        DataValue args{{"actorValueFormId", 4}, {"actorValueSession", generation}, {"delta", -2}};
        Require(Value("check_damage_modifier", args) == -1, "Lost signed delta.");
        Value("check_temporary_modifiers");
        Require(player.modifierChecks == 1, "Modifier check did not run once.");
        Require(Value("modify_special", args) == 3, "Wrong base value after change.");
        args["delta"] = 0;
        Value("modify_special", args);
        Require(player.changes == 1, "Zero delta triggered a second mutation.");
        args["delta"] = 1e100;
        Reject("modify_special", args);
        args["delta"] = 1;
        args["actorValueFormId"] = 5;
        Reject("modify_special", args);
        args["amount"] = 0.25;
        args["sourceFormId"] = 6;
        args["sourceSession"] = generation;
        Value("use_skill", args);
        Require(player.skill == 0.25f, "Skill amount or source lost.");
        args["sourceSession"] = generation + 1;
        Reject("use_skill", args);

        DataValue reward{{"amount", 7.5}, {"direct", true}, {"actionTargetFormId", 6},
            {"actionTargetSession", generation}, {"killWeaponFormId", nullptr}, {"killWeaponSession", nullptr}};
        Value("reward_experience", reward);
        reward["killWeaponSession"] = generation;
        Reject("reward_experience", reward);
        reward["killWeaponSession"] = nullptr;
        reward["amount"] = -1;
        Reject("reward_experience", reward);
        Require(player.experience == 7.5f && player.changes == 1, "Rejected command mutated the actor.");

        onGameThread = false;
        Reject("apply_perks_from_base");
        onGameThread = true;
        session.Reset();
        Reject("apply_perks_from_base");
        Require(player.applications == 1, "Stale or off-thread command reached the actor.");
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
        CheckVisitorFailures();
        Fixture fixture;
        {
            f4forge::forms::RouteSet routes(fixture.channel);
            f4forge::actors::progression::RegisterRoutes<Engine>(routes, fixture.session);
            Require(fixture.channel.RegisteredMethods().size() == 13, "Incomplete progression routes.");
            fixture.CheckPerks();
            fixture.CheckCasting();
            fixture.CheckValues();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Progression routes survived shutdown.");
        std::cout << "Perk entries, casting, skill and actor value tests passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
