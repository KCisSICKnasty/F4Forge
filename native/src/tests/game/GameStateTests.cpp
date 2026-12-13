#include "fixture.h"
#include "../../modules/game/state_routes.h"

namespace
{
using fixture::Require;

struct PositionEvent
{
    enum EVENT_TYPE : std::int32_t
    {
        kPrePositionPlayer = 0,
        kFinishPositionPlayer = 4
    };

    EVENT_TYPE type;
    bool noLoadScreen;
};

struct Player
{
    static inline Player* instance = nullptr;

    static Player* GetSingleton()
    {
        return instance;
    }
};

enum class Control
{
    Continue,
    Stop
};

struct Main
{
    static inline Main* instance = nullptr;
    static inline bool loaded = false;
    int calls = 0;
    PositionEvent lastEvent{};

    static Main* GetSingleton()
    {
        return instance;
    }

    static bool QGameDataLoaded()
    {
        return loaded;
    }

    static bool QGameSystemsShouldUpdate()
    {
        return false;
    }

    Control ProcessEvent(const PositionEvent& event, Player* source)
    {
        Require(source && source == Player::instance, "Incorrect player source.");
        ++calls;
        lastEvent = event;
        return event.noLoadScreen ? Control::Stop : Control::Continue;
    }
};

const f4forge::ComponentRegistration component(
    f4forge::game::MakeComponent<f4forge::game::state::Register<Main, Player, PositionEvent>>("game.state"));

void CheckState(fixture::Fixture& test)
{
    const auto process = "game.state.process_player_position";
    const f4forge::DataValue finish{{"phase", 4}, {"noLoadScreen", true}};
    Main main;
    Player player;
    Main::instance = &main;
    Player::instance = &player;
    Require(test.Value("game.state.is_data_loaded") == false, "Lost unloaded state.");
    test.Reject(process, finish);

    Main::loaded = true;
    Require(test.Value("game.state.is_data_loaded") == true, "Lost loaded state.");
    Require(test.Value("game.state.should_systems_update") == false, "Update flag is independent.");
    Main::instance = nullptr;
    test.Reject(process, finish);
    Main::instance = &main;
    Player::instance = nullptr;
    test.Reject(process, finish);
    Player::instance = &player;

    test.Reject(process, {{"phase", -1}, {"noLoadScreen", true}});
    test.Reject(process, {{"phase", 5}, {"noLoadScreen", false}});
    test.Reject(process, {{"phase", 1.5}, {"noLoadScreen", false}});
    test.Reject(process, {{"phase", 2}, {"noLoadScreen", 0}});
    Require(main.calls == 0, "Invalid positioning event reached Main.");

    Require(test.Value(process, finish) == 1, "Lost stop decision.");
    Require(main.lastEvent.type == PositionEvent::kFinishPositionPlayer && main.lastEvent.noLoadScreen,
        "Incorrect finish event.");
    Require(test.Value(process, {{"phase", 0}, {"noLoadScreen", false}}) == 0, "Lost continue decision.");
    Require(main.calls == 2 && main.lastEvent.type == PositionEvent::kPrePositionPlayer,
        "Expected one call per event.");
}
}

int main()
{
    return fixture::Run(CheckState);
}
