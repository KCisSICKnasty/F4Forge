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

    DataValue Stack(std::uint32_t index)
    {
        return {{"itemFormId", 40}, {"stackIndex", index},
            {"fingerprint", f4forge::inventory::Fingerprint(Engine::State(index))}};
    }

    void CheckItems()
    {
        auto& actor = Engine::player;
        DataValue input{{"itemFormId", 40}, {"itemSession", generation}, {"count", 2},
            {"id", UINT32_MAX}, {"objectType", 2}, {"matchType", 0}};
        const auto result = Value("has_objects", input);
        Require(result.at("found") == true && result.at("matchType") == 2, "Lost package result.");
        input["objectType"] = 30;
        Reject("has_objects", input);
        input["pickUp"] = true;
        input["use"] = false;
        Value("play_pick_up_sound", input);
        Require(actor.played, "Incorrect sound options.");
        input["targetFormId"] = 50;
        input["targetSession"] = generation + 1;
        input["playSounds"] = true;
        Reject("pick_up_object", input);
        input["targetSession"] = generation;
        Value("pick_up_object", input);
        Require(actor.pickedUp, "Incorrect pickup.");
        input["count"] = 3;
        Reject("pick_up_object", input);
        input["count"] = 0;
        Reject("pick_up_object", input);

        auto selected = Stack(1);
        Require(Value("drink_potion", selected) == true, "Wrong potion stack.");
        selected["playSounds"] = true;
        Reject("unequip_object", selected);
        selected["fingerprint"] = 0;
        Reject("drink_potion", selected);
        selected = Stack(0);
        selected["playSounds"] = true;
        Value("unequip_object", selected);
        const auto& params = actor.unequipped;
        Require(params.stackID == 0 && params.number == 2 && params.applyNow && params.playEquipSounds,
            "Incorrect actor unequip arguments.");
    }

    void CheckDropAndReset()
    {
        DataValue point{{"x", -1}, {"y", 2}, {"z", 3}};
        DataValue input{{"items", DataValue::array({Stack(1), Stack(0)})}, {"count", 3},
            {"position", point}, {"rotation", point}};
        Require(Value("drop_items", input) == 50, "Lost drop order, placement or result.");
        input["count"] = 5;
        Reject("drop_items", input);
        input["count"] = 1;
        input["items"][1] = Stack(1);
        Reject("drop_items", input);
        input["items"][1] = Stack(2);
        Reject("drop_items", input);
        input["items"][1] = Stack(UINT32_MAX);
        Reject("drop_items", input);
        input["items"][1] = Stack(0);
        input["items"][1]["itemFormId"] = 41;
        Reject("drop_items", input);
        input["items"][1] = Stack(0);
        input["items"][1]["fingerprint"] = 0;
        Reject("drop_items", input);
        input["items"] = DataValue::array();
        Reject("drop_items", input);
        input["items"].push_back(Stack(0));
        input["rotation"]["x"] = "invalid";
        Reject("drop_items", input);
        Require(Engine::drops == 1, "Invalid request changed the inventory.");
        input["position"] = nullptr;
        input["rotation"] = nullptr;
        Require(Value("drop_items", input).is_null(), "Missing reference should return null.");

        DataValue reset{{"reloadAll", true}, {"additionalFlags", 3}, {"queueReset", false}, {"excludeFlags", 2048}};
        Value("reset_3d_with_options", reset);
        Require(Engine::player.reset, "Incorrect reset options.");
        reset["excludeFlags"] = 4096;
        Reject("reset_3d_with_options", reset);
        reset["excludeFlags"] = 0;
        Engine::player.loaded = false;
        Reject("reset_3d_with_options", reset);
        reset["queueReset"] = true;
        Value("reset_3d_with_options", reset);
        Engine::player.loaded = true;
    }

    void CheckEquipment()
    {
        auto& actor = Engine::player;
        auto input = Stack(0);
        input["equipIndex"] = UINT32_MAX;
        Reject("get_equipped_item", input);
        input["equipIndex"] = 1;
        Require(Value("get_equipped_item", input).is_null(), "Expected empty slot.");
        Reject("reload_weapon", input);
        input["equipIndex"] = 0;
        Require(Value("get_equipped_item", input).at("itemFormId") == 40, "Wrong slot.");
        Require(Value("get_current_ammo", input).is_null(), "Expected empty ammo.");
        Require(Value("get_current_fire_location", input).is_null(), "Expected no location.");
        input["ammoFormId"] = 41;
        input["ammoSession"] = generation + 1;
        Reject("set_current_ammo", input);
        input["ammoSession"] = generation;
        Require(Value("set_current_ammo", input) == true, "Ammo did not change.");
        Require(Value("get_current_ammo", input).at("session") == generation, "Lost session.");
        Require(Value("get_current_fire_location", input).at("z") == -3, "Lost coordinate.");
        input["count"] = UINT32_MAX;
        Value("set_current_ammo_count", input);
        Require(actor.count == UINT32_MAX, "Truncated count.");
        input["count"] = UINT64_MAX;
        Reject("set_current_ammo_count", input);
        Require(Value("reload_weapon", input) == false, "Reload result ignored.");
        input["shotCount"] = 0;
        Reject("use_ammo", input);
        input["shotCount"] = UINT32_MAX;
        Require(Value("use_ammo", input) == UINT32_MAX, "Truncated engine result.");
        input["state"] = 1;
        input["enabled"] = true;
        Reject("set_gun_state", input);
        Value("set_hands_drawn", {{"draw", true}});
        Value("set_gun_state", input);
        Require(actor.enabled, "State toggle ignored.");
        input["state"] = 9;
        Reject("set_gun_state", input);
        Value("attach_arrow", input);
        Require(actor.arrow, "Attachment failed.");
        Value("detach_arrow", input);
        Require(!actor.arrow, "Detachment failed.");
        input["drawn"] = false;
        Reject("reparent_weapon", input);
        input["drawn"] = true;
        Value("reparent_weapon", input);
        Require(actor.reparented, "Reparent failed.");
        actor.biped = false;
        Reject("attach_arrow", input);
        Reject("detach_arrow", input);
        Reject("reparent_weapon", input);
        input["fingerprint"] = 0;
        Reject("use_ammo", input);
        actor.active = false;
        Reject("get_current_ammo", input);
        actor.active = true;
        onGameThread = false;
        Reject("get_equipped_item", input);
        onGameThread = true;
        session.Reset();
        Reject("get_equipped_item", input);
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
            f4forge::actors::items::RegisterItemActions<Engine>(routes, fixture.session);
            f4forge::actors::items::RegisterLoadout<Engine>(routes, fixture.session);
            Require(fixture.channel.RegisteredMethods().size() == 19, "Incomplete item routes.");
            fixture.CheckItems();
            fixture.CheckDropAndReset();
            fixture.CheckEquipment();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Item routes survived shutdown.");
        std::cout << "Actor inventory, equipment and scene tests passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
