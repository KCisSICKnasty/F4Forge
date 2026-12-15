#include "fixture.h"
#include "../../modules/game/world/lifecycle.h"

namespace
{
using fixture::DataValue;
using fixture::Require;

void CheckWorld(fixture::Fixture& test)
{
    auto& channel = test.channel;
    auto& events = channel.Events();
    bool available = false;
    int scheduled = 0;
    bool delayed = false;
    std::optional<std::uint64_t> checkedSession;
    auto world = std::make_shared<f4forge::game::world::Lifecycle>(channel,
        [&](std::optional<std::uint64_t> session) {
            checkedSession = session;
            return available;
        },
        [&](bool retry) {
            ++scheduled;
            delayed = retry;
        });
    world->Start();

    std::vector<DataValue> entries;
    std::vector<std::uint64_t> departures;
    const auto ready = events.Subscribe("game.world.ready", [&](const DataValue& data) {
        entries.push_back(data);
    });
    const auto unloading = events.Subscribe("game.world.unloading", [&](const DataValue& data) {
        departures.push_back(data.at("worldId").get<std::uint64_t>());
    });
    const auto snapshot = [&] {
        return test.Value("game.world.get_readiness");
    };
    const auto loading = [&](bool opening) {
        events.Publish("game.menu.changed", {{"menuName", "LoadingMenu"}, {"opening", opening}});
    };
    const auto check = [&] {
        Require(scheduled == 1, "Expected exactly one pending game-thread check.");
        --scheduled;
        world->Check();
    };

    events.Publish("game.data.ready", {{"ready", true}});
    Require(scheduled == 0 && snapshot().at("isReady") == false, "Data alone started a world.");
    loading(true);
    events.Publish("game.new", {});
    Require(scheduled == 0, "Started behind a loading screen.");
    loading(false);
    events.Publish("game.player.cell.changed", {});
    check();
    Require(delayed && entries.empty(), "Missing player did not defer entry.");
    available = true;
    check();
    Require(entries.size() == 1 && entries[0].at("firstEntry") == true, "Missing first entry.");
    Require(snapshot().at("isReady") == true && !checkedSession, "New game required a co-save.");

    loading(true);
    Require(snapshot().at("isReady") == false, "Temporary loading screen did not suspend calls.");
    loading(false);
    check();
    Require(entries.size() == 2 && entries[1].at("firstEntry") == false, "Travel repeated first entry.");
    Require(departures.empty(), "Travel invalidated the world.");

    available = false;
    Require(snapshot().at("isReady") == false && delayed, "A stale live check allowed execution.");
    events.Publish("game.save.loading", {});
    available = true;
    check();
    Require(departures == std::vector<std::uint64_t>{1} && entries.size() == 2, "Stale check entered a load.");
    events.Publish("game.save.loaded", {{"success", true}});
    loading(false);
    Require(scheduled == 0 && snapshot().at("isReady") == false, "Skipped restoration.");
    events.Publish("game.forms.restored", {{"session", 17}});
    check();
    Require(checkedSession == 17 && entries.size() == 3, "Restored session was not checked.");
    Require(entries.back().at("worldId") == 2 && entries.back().at("firstEntry") == true,
        "Loaded save did not get its own first entry.");

    events.Publish("game.save.loading", {});
    events.Publish("game.save.loaded", {{"success", false}});
    events.Publish("game.forms.restored", {{"session", 17}});
    Require(scheduled == 0 && departures.back() == 3, "Failed load accepted stale restoration.");
    events.Publish("game.new", {});
    events.Publish("game.menu.changed", {{"menuName", "MainMenu"}, {"opening", true}});
    check();
    Require(departures.back() == 4 && entries.size() == 3, "Returned to a stale world from the menu.");

    events.Publish("game.new", {});
    events.Publish("game.data.ready", {{"ready", false}});
    check();
    Require(departures.back() == 5 && snapshot().at("isReady") == false, "Data unload left a ready world.");
    events.Publish("game.new", {});
    Require(scheduled == 0, "New game bypassed missing data.");
    events.Publish("game.data.ready", {{"ready", true}});
    check();
    Require(entries.size() == 4 && entries.back().at("worldId") == 6, "Late data readiness lost the new game.");
    events.Publish("game.save.loading", {});
    events.Publish("game.save.loaded", {{"success", true}});
    loading(true);
    events.Publish("game.forms.restored", {{"session", 24}});
    Require(scheduled == 0, "Form restoration bypassed a loading screen.");
    loading(false);
    check();
    Require(checkedSession == 24 && entries.size() == 5, "Late loading screen closure lost the save.");

    events.Publish("game.menu.changed", {{"menuName", "MainMenu"}, {"opening", true}});
    loading(true);
    events.Publish("game.menu.changed", {{"menuName", "MainMenu"}, {"opening", false}});
    events.Publish("game.player.cell.changed", {});
    Require(scheduled == 0, "Console travel ignored the loading screen.");
    available = false;
    loading(false);
    check();
    Require(delayed && entries.size() == 5, "A cell event alone authorized a world.");
    available = true;
    check();
    Require(entries.size() == 6 && entries.back().at("firstEntry") == true && !checkedSession,
        "Console travel from the main menu did not enter a fresh world.");
    events.Publish("game.player.cell.changed", {});
    Require(scheduled == 0, "A later cell change repeated world entry.");

    events.Publish("game.save.loading", {});
    events.Publish("game.player.cell.changed", {});
    events.Publish("game.save.loaded", {{"success", true}});
    events.Publish("game.player.cell.changed", {});
    Require(scheduled == 0, "A cell change skipped save restoration.");

    events.Unsubscribe(ready);
    events.Unsubscribe(unloading);
    world.reset();
    events.Publish("game.new", {});
    Require(scheduled == 0 && channel.RegisteredMethods().empty(), "World state leaked after shutdown.");
}
}

int main()
{
    return fixture::Run(CheckWorld);
}
