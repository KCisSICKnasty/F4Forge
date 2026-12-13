#include "player_fixture.h"
#include "../../modules/player/archive_access.h"
#include "../../modules/player/state_routes.h"

namespace fixture::player
{
namespace
{
struct SaveBuffer
{
    int value = 0;
};

struct LoadBuffer
{
    int value;
};

struct LookInput
{
    float x;
    float y;
};

struct StateCamera;

struct Third
{
    static constexpr std::uint32_t STATE = 8;
    StateCamera* camera;
    StateId id{STATE};
    std::shared_ptr<Third> proposed;
    bool active = false;
    bool freeRotation = false;
    bool modified = false;
    bool drawn = false;
    int rotations = 0;
    LookInput look{};

    void Begin()
    {
        active = true;
    }

    void End()
    {
        active = false;
    }

    void Update(std::shared_ptr<Third>& next)
    {
        next = proposed;
    }

    void SaveGame(SaveBuffer* buffer)
    {
        buffer->value = rotations;
    }

    void LoadGame(LoadBuffer* buffer)
    {
        rotations = buffer->value;
    }

    void Revert(LoadBuffer* buffer)
    {
        rotations = -buffer->value;
    }

    bool GetFreeRotationMode() const
    {
        return freeRotation;
    }

    void SetFreeRotationMode(bool enabled, bool modify)
    {
        freeRotation = enabled;
        modified = modify;
    }

    void HandleLookInput(const LookInput& value)
    {
        look = value;
    }

    void ProcessWeaponDrawnChange(bool value)
    {
        drawn = value;
    }

    void UpdateRotation()
    {
        ++rotations;
    }
};

struct StateCamera
{
    static inline StateCamera* instance = nullptr;
    std::shared_ptr<Third> slot;
    std::shared_ptr<Third> current;

    static StateCamera* GetSingleton()
    {
        return instance;
    }

    auto GetCameraCurrentState() const
    {
        return current;
    }

    auto GetState(std::uint32_t id) const
    {
        return id == Third::STATE ? slot : nullptr;
    }

    template<class T>
    auto GetState() const
    {
        return GetState(T::STATE);
    }
};

struct StateEngine : Engine
{
    using Camera = StateCamera;
    using Third = player::Third;
    using LookInput = player::LookInput;
    using SaveBuffer = player::SaveBuffer;
    using LoadBuffer = player::LoadBuffer;

    static inline bool validType = true;

    static bool IsThirdPerson(Third*)
    {
        return validType;
    }
};

const f4forge::ComponentRegistration states(
    f4forge::game::MakeComponent<f4forge::player::RegisterStateRoutes<StateEngine>>("player.camera.states"));

void CheckStates(Fixture& test)
{
    StateCamera camera;
    StateCamera::instance = &camera;
    test.Reject("player.camera.get_free_rotation");
    camera.slot = std::make_shared<Third>();
    auto& state = *camera.slot;
    state.camera = &camera;
    Require(test.Value("player.camera.get_free_rotation") == false, "Incorrect initial rotation.");
    test.Reject("player.camera.update_rotation");
    camera.current = camera.slot;
    StateEngine::validType = false;
    test.Reject("player.camera.update_rotation");
    StateEngine::validType = true;
    test.Reject("player.camera.begin_state", {{"state", 0}});
    Require(!state.active, "A stale begin request reached the active state.");
    const DataValue expected{{"state", 8}};
    test.Value("player.camera.begin_state", expected);
    Require(state.active, "Begin did not run.");
    Require(test.Value("player.camera.update_state", expected).is_null(), "Missing transition must be null.");
    state.proposed = std::make_shared<Third>();
    state.proposed->id.value = 3;
    Require(test.Value("player.camera.update_state", expected) == 3, "Lost transition.");
    Require(camera.current == camera.slot, "State update should not commit a transition.");

    test.Value("player.camera.set_free_rotation", {{"enabled", true}, {"modifyRotation", false}});
    Require(state.freeRotation && !state.modified, "Rotation flags were exchanged.");
    test.Reject("player.camera.handle_look_input", {{"x", 1}, {"y", 1e100}});
    test.Value("player.camera.handle_look_input", {{"x", -1.5}, {"y", 0.5}});
    Require(state.look.x == -1.5F && state.look.y == 0.5F, "Look axes were changed.");
    test.Value("player.camera.process_weapon_drawn_change", {{"drawn", true}});
    test.Value("player.camera.update_rotation");
    Require(state.drawn && state.rotations == 1, "Missing third-person update.");
    test.Value("player.camera.end_state", expected);
    Require(!state.active, "End did not run.");

    using Archive = f4forge::player::ArchiveAccess<StateEngine>;
    Engine::ready = false;
    SaveBuffer save;
    Archive::Save(8, save);
    Require(save.value == 1, "Save did not receive the original buffer.");
    LoadBuffer load{7};
    Archive::Load(8, load);
    Require(state.rotations == 7, "Load did not receive the original buffer.");
    Archive::Revert(8, load);
    Require(state.rotations == -7, "Revert did not receive the original buffer.");
    bool rejected = false;
    try
    {
        Archive::Save(13, save);
    }
    catch (const std::invalid_argument&)
    {
        rejected = true;
    }
    Require(rejected && save.value == 1, "Invalid slot reached the archive.");
}
}
}

int main()
{
    return fixture::Run(fixture::player::CheckStates);
}
