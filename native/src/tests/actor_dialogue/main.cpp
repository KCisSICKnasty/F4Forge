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

    void CheckSpeech()
    {
        auto& actor = *Engine::npc;
        const auto response = Value("get_response");
        actor.response.clear();
        Require(response == "R\xC3\xA9ponse", "Lost copied response.");
        Require(Value("get_speaking_archetype").is_null(), "Expected missing keyword.");
        fixture::Form keyword;
        actor.keyword = &keyword;
        const auto snapshot = Value("get_speaking_archetype");
        Require(snapshot.at("session") == generation && snapshot.at("type") == "KYWD", "Invalid keyword.");
        actor.keyword = nullptr;
        Reject("set_speaking_done", {{"done", true}});
        Reject("end_dialogue");
        DataValue input{{"targetFormId", 21}, {"targetSession", generation},
            {"locationPackageFormId", nullptr}, {"locationPackageSession", nullptr},
            {"secondaryLocationPackageFormId", nullptr}, {"secondaryLocationPackageSession", nullptr}};
        Require(Value("start_dialogue", input) == false, "Engine refusal was lost.");
        input["locationPackageFormId"] = 30;
        Reject("start_dialogue", input);
        input["locationPackageSession"] = generation;
        input["secondaryLocationPackageSession"] = generation + 1;
        Reject("start_dialogue", input);
        input["secondaryLocationPackageSession"] = nullptr;
        Require(Value("start_dialogue", input) == true, "Expected one supplied location.");
        Reject("start_dialogue", input);
        Value("set_in_dialogue_with_player", {{"inDialogue", true}});
        Require(actor.playerPartner, "Dialogue flag was lost.");
        Require(Value("is_speaking_done") == false, "Unexpected completion.");
        Require(Value("update_voice_timer", {{"force", true}}) == 0.5, "Force flag was lost.");
        Value("set_speaking_done", {{"done", true}});
        Reject("update_voice_timer", {{"force", false}});
        Require(Value("is_speaking_done") == true, "Missing completion.");
        Value("set_speaking_done", {{"done", false}});
        actor.voiceTimer = 0;
        Reject("update_voice_timer", {{"force", true}});
        Value("end_dialogue");
        Require(!actor.dialogue, "Dialogue did not end.");
    }

    void CheckPackages()
    {
        auto& actor = *Engine::npc;
        const DataValue interrupt{{"notRunOnceDialogue", true}};
        Reject("end_interrupt_package", interrupt);
        Value("start_do_nothing_package");
        Value("end_interrupt_package", interrupt);
        Require(!actor.interrupt, "Interrupt flag was lost.");

        DataValue input{{"packageFormId", 30}, {"packageSession", generation}, {"temporary", true},
            {"created", true}, {"allowFromFurniture", true}};
        Reject("assign_package", input);
        input["created"] = false;
        Value("assign_package", input);
        Require(actor.assigned, "Incorrect package flags.");
        input["packageSession"] = generation + 1;
        Reject("assign_package", input);

        DataValue flee{{"fleeFromFormId", 21}, {"fleeFromSession", generation}, {"runOnce", true},
            {"knows", false}, {"combatMode", true}, {"fromDistance", 1}, {"toDistance", 2},
            {"destinationCellFormId", 32}, {"destinationCellSession", generation},
            {"destinationFormId", 21}, {"destinationSession", generation}};
        Reject("start_flee", flee);
        Engine::target->cell = &Engine::cell;
        flee["fromDistance"] = -1;
        Reject("start_flee", flee);
        flee["fromDistance"] = 1;
        flee["toDistance"] = "bad";
        Reject("start_flee", flee);
        flee["toDistance"] = 2;
        Value("start_flee", flee);
        Require(actor.fled, "Incorrect flee arguments.");
        flee["fleeFromFormId"] = 20;
        Reject("start_flee", flee);
    }

    void CheckInteractions()
    {
        auto& actor = *Engine::npc;
        DataValue input{{"furnitureFormId", 33}, {"furnitureSession", generation}, {"markerIndex", 2}};
        Reject("place_in_furniture", input);
        input["markerIndex"] = 1;
        Require(Value("place_in_furniture", input) == true, "Wrong marker.");
        Reject("place_in_furniture", input);
        Value("start_get_up_package");
        Reject("start_get_up_package");
        Require(Value("place_on_mount") == false, "Mount result lost.");
        actor.interacting = true;
        Value("stop_interaction", {{"instance", true}, {"moveActor", false}, {"update3D", true}});
        Require(!actor.interacting, "Interaction options were lost.");

        input["actionFormId"] = 31;
        input["actionSession"] = generation;
        input["targetFormId"] = nullptr;
        input["targetSession"] = nullptr;
        Require(Value("perform_action", input) == true, "Null action target was lost.");
        input["targetFormId"] = 21;
        Reject("perform_action", input);
        input["targetSession"] = generation;
        Require(Value("perform_action", input) == false, "Action result was lost.");

        DataValue sound{{"editorName", "Chime"}, {"usageFlags", UINT32_MAX}};
        const auto status = Value("play_sound", sound);
        Require(status.at("valid") == true && status.at("playing") == true, "Incorrect sound status.");
        sound["editorName"] = std::string("a\0b", 3);
        Reject("play_sound", sound);
        sound["editorName"] = "Loop";
        sound["loop"] = true;
        Reject("play_sound", sound);
        Require(!fixture::Sound::stopped, "An explicit loop reached the engine.");
        sound["loop"] = false;
        Reject("play_sound", sound);
        Require(fixture::Sound::stopped, "Looping envelope was left running.");

        Require(Value("set_cannibal", {{"enabled", true}}) == false, "Expected readback from the actor.");
        Require(Value("set_vampire_feed", {{"enabled", true}}) == false, "Expected ignored setter.");
        Reject("start_cannibal_package", input);
        Value("start_vampire_feed_package", input);
        Require(actor.fed, "Furniture did not reach the package.");
        Engine::target->dead = true;
        Reject("start_vampire_feed_package", input);
        Value("start_cannibal_package", input);
        Require(actor.consumed, "Dead target not accepted.");
        input["targetFormId"] = 20;
        Reject("start_cannibal_package", input);
        actor.active = false;
        Reject("start_do_nothing_package");
        onGameThread = false;
        Reject("get_response");
        onGameThread = true;
        session.Reset();
        Reject("is_speaking_done");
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
            f4forge::actors::dialogue::RegisterRoutes<Engine>(routes, fixture.session);
            Require(fixture.channel.RegisteredMethods().size() == 22, "Incomplete dialogue routes.");
            fixture.CheckSpeech();
            fixture.CheckPackages();
            fixture.CheckInteractions();
        }
        Require(fixture.channel.RegisteredMethods().empty(), "Dialogue routes survived shutdown.");
        std::cout << "Dialogue, package and interaction tests passed.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
