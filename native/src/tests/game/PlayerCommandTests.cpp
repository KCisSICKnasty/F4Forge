#include "player_fixture.h"
#include "../../modules/player/command_routes.h"

namespace fixture::player
{
namespace
{
struct CommandCamera : Camera
{
    static inline CommandCamera* instance = nullptr;
    std::vector<std::shared_ptr<State>> tempReturnStates;
    int* cameraRoot = nullptr;
    int* furniture = nullptr;
    int updates = 0;
    bool enabled = false;
    bool pipboy = false;
    bool frozen = false;

    static CommandCamera* GetSingleton()
    {
        return instance;
    }

    void SetCameraRoot(int* root)
    {
        cameraRoot = root;
    }

    void SetEnabled(bool value)
    {
        enabled = value;
    }

    void Update()
    {
        ++updates;
    }

    void SetState(State* state)
    {
        current = GetState(state->id.value);
    }

    State* PushState(std::uint32_t id)
    {
        tempReturnStates.push_back(current);
        current = GetState(id);
        return current.get();
    }

    State* PopState()
    {
        current = tempReturnStates.back();
        tempReturnStates.pop_back();
        return current.get();
    }

    void StartFurnitureMode(int* target)
    {
        furniture = target;
    }

    void StartPipboyMode(bool force)
    {
        pipboy = force;
    }

    void StopPipboyMode()
    {
        pipboy = false;
    }

    void ToggleFreeCameraMode(bool freeze)
    {
        frozen = freeze;
    }
};

struct Commands : Engine
{
    using Camera = CommandCamera;
    using Player = Commands;
    using Main = Commands;
    using Queue = Commands;

    static inline Commands* instance = nullptr;
    static inline auto target = std::make_shared<int>(1);
    int* spectator = nullptr;
    bool show = false;
    float fov = 0;

    static Commands* GetSingleton()
    {
        return instance;
    }

    static auto WorldRootCamera()
    {
        return player::Main::root;
    }

    static auto RequireActor(std::uint32_t id)
    {
        Require(id == 20, "Unknown actor.");
        return target;
    }

    static auto RequireRoot(std::uint32_t id)
    {
        Require(id == 21, "Unknown node.");
        return target;
    }

    static auto RequireFurniture(std::uint32_t id)
    {
        Require(id == 22, "Unknown furniture.");
        return target;
    }

    void InitiateSpectator(int* actor)
    {
        spectator = actor;
    }

    void QueueShow1stPerson(bool visible)
    {
        show = visible;
    }

    void SetCameraFOV(float degrees)
    {
        fov = degrees;
    }
};

const f4forge::ComponentRegistration commands(
    f4forge::game::MakeComponent<f4forge::player::RegisterCommands<Commands>>("player.commands"));

void CheckCommands(Fixture& test)
{
    Commands engine;
    CommandCamera camera;
    CommandCamera::instance = &camera;
    test.Reject("player.show_first_person", {{"show", true}});
    Commands::instance = &engine;
    test.Value("player.show_first_person", {{"show", true}});
    Require(engine.show, "First-person visibility was lost.");

    const auto fov = "player.camera.set_fov";
    test.Reject(fov, {{"degrees", 80}});
    WorldCamera world;
    Main::root = &world;
    test.Reject(fov, {{"degrees", 0}});
    test.Reject(fov, {{"degrees", 180}});
    test.Reject(fov, {{"degrees", "90"}});
    Require(engine.fov == 0, "Invalid FOV reached the engine.");
    test.Value(fov, {{"degrees", 92.5}});
    Require(engine.fov == 92.5F, "FOV was truncated.");

    test.Reject("player.camera.push_state", {{"state", 13}});
    test.Reject("player.camera.set_state", {{"state", 0}});
    Require(test.Value("player.camera.pop_state").is_null(), "Empty stack did not return null.");
    camera.states[0] = std::make_shared<State>(&camera, StateId{0});
    camera.states[8] = std::make_shared<State>(&camera, StateId{8});
    test.Value("player.camera.set_state", {{"state", 0}});
    Require(test.Value("player.camera.push_state", {{"state", 8}}) == 8, "Wrong push result.");
    Require(test.Value("player.camera.pop_state") == 0, "Wrong return state.");

    test.Reject("player.camera.update");
    test.Reject("player.camera.set_root", {{"formId", 21}, {"session", 41}});
    test.Reject("player.initiate_spectator", {{"formId", 20}, {"session", 0}});
    test.Reject("player.camera.start_furniture", {{"formId", 20}, {"session", 42}});
    Require(!camera.cameraRoot && !engine.spectator && !camera.furniture, "Invalid targets were accepted.");
    test.Value("player.camera.set_root", {{"formId", 21}, {"session", 42}});
    test.Value("player.camera.start_furniture", {{"formId", 22}, {"session", 42}});
    test.Value("player.initiate_spectator", {{"formId", 20}, {"session", 42}});
    Require(camera.cameraRoot && camera.furniture && engine.spectator, "Missing resolved target.");

    test.Value("player.camera.set_enabled", {{"enabled", true}});
    test.Value("player.camera.update");
    test.Value("player.camera.start_pipboy", {{"force", true}});
    Require(camera.enabled && camera.updates == 1 && camera.pipboy, "Lost camera command.");
    test.Value("player.camera.stop_pipboy");
    test.Reject("player.camera.toggle_free", {{"freezeTime", 1}});
    test.Value("player.camera.toggle_free", {{"freezeTime", true}});
    Require(!camera.pipboy && camera.frozen, "Wrong mode flags.");
}
}
}

int main()
{
    return fixture::Run(fixture::player::CheckCommands);
}
