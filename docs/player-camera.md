# Player and camera

Create `GamePlayer` and `GameCamera` with the owning plugin's context.
Their async methods run on the shared game thread and accept a cancellation
token for work that has not started. Run these operations after the game
world becomes available. During a load the native routes reject requests.

```csharp
using F4Forge.Net.Player;
using F4Forge.Net.Player.Camera;

var player = new GamePlayer(context);
var camera = new GameCamera(context);

var difficulty = await player.GetPlayerDifficultyAsync();
var state = await camera.GetCurrentCameraStateAsync();
var position = await camera.GetCameraPositionAsync(addPlayerPosition: true);
```

To make multiple observations during one game-thread callback, use the
[typed operations](operations.md) directly. Import the corresponding
`Queries` or `Commands` namespace under `F4Forge.Net.Player` or
`F4Forge.Net.Player.Camera`.

```csharp
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Camera.Queries;
using F4Forge.Net.Threading;

var thread = new GameThread(context);
var pose = await thread.RunAsync(() =>
{
    var translation = context.Messages.Query(new GetCameraTranslation());
    var rotation = context.Messages.Query(new GetCameraRotation());
    return (translation, rotation);
});
```

The tables list operation names. Append `Async` to the name for the
corresponding facade method. Acknowledgements are Boolean values. A
`true` result means the native call returned. The engine can defer or
ignore a request. A native failure is reported through `MessageException`.

## GamePlayer

| Operation | Channel method | Result |
| --- | --- | --- |
| `GetPlayerDifficulty` | `player.get_difficulty` | `DifficultyLevel` |
| `GetPlayerHandle` | `player.get_handle` | `uint?` |
| `IsPlayerInGodMode` | `player.is_god_mode` | `bool` |
| `IsPlayerImmortal` | `player.is_immortal` | `bool` |
| `InitiateSpectator(actor)` | `player.initiate_spectator` | Acknowledgement |
| `ShowFirstPerson(show)` | `player.show_first_person` | Acknowledgement |

The handle is a transient unsigned value. Use the existing
`new GameObjects(context.Messages).Query(new GetPlayer())` to obtain a
scoped actor for other operations. Resolve it again after loading a save.
The spectator command takes a loaded actor. The base implementation in
CommonLibF4 can ignore the request. First-person visibility uses the engine's
`QueueShow1stPerson` action and can take effect later.

## GameCamera queries

| Operation | Channel method | Result |
| --- | --- | --- |
| `GetWorldRootCamera` | `player.camera.get_world_root` | `WorldCameraSnapshot?` |
| `GetCameraPosition(addPlayerPosition)` | `player.camera.get_position` | `Position?` |
| `GetCurrentCameraState` | `player.camera.get_current_state` | `CameraState?` |
| `GetCameraState(state)` | `player.camera.get_state` | `CameraStateSnapshot?` |
| `IsCameraState(state)` | `player.camera.is_state` | `bool` |
| `GetCameraTranslation` | `player.camera.get_translation` | `Position` |
| `GetCameraRotation` | `player.camera.get_rotation` | `CameraRotation` |
| `GetFreeRotationMode` | `player.camera.get_free_rotation` | `bool` |

- `GetCameraPosition` defaults to adding the player's position. A failed
  engine lookup returns null, preserving a valid zero vector.
- `GetWorldRootCamera` copies the world position, clipping distances and
  orthographic flag. The active state supplies a separate translation and
  a quaternion in W, X, Y, Z order. Transform reads reject non-finite values.
- State indices run from `FirstPerson` (0) through `Dialogue` (12).
  An empty slot or missing current state yields null. The slot snapshot
  reports whether the slot and active state refer to the same object.
  `IsCameraState` calls the engine's own comparison.
- Native code resolves the camera and player singletons per request.
  It uses the indexed state lookup for general slots and checks the
  third-person type before calling the typed `GetState<ThirdPersonState>()`.
  The existing actor query `ShouldActorPivotToFaceCamera` remains in
  `F4Forge.Net.Actors.Queries`.

## GameCamera commands

| Operation | Channel method | Result |
| --- | --- | --- |
| `SetCameraFov(degrees)` | `player.camera.set_fov` | Acknowledgement |
| `SetCameraEnabled(enabled)` | `player.camera.set_enabled` | Acknowledgement |
| `SetCameraRoot(target)` | `player.camera.set_root` | Acknowledgement |
| `UpdateCamera` | `player.camera.update` | Acknowledgement |
| `PushCameraState(state)` | `player.camera.push_state` | `CameraState?` |
| `PopCameraState` | `player.camera.pop_state` | `CameraState?` |
| `SetCameraState(state)` | `player.camera.set_state` | Acknowledgement |
| `StartFurnitureMode(furniture)` | `player.camera.start_furniture` | Acknowledgement |
| `StartPipboyMode(force)` | `player.camera.start_pipboy` | Acknowledgement |
| `StopPipboyMode` | `player.camera.stop_pipboy` | Acknowledgement |
| `ToggleFreeCameraMode(freezeTime)` | `player.camera.toggle_free` | Acknowledgement |
| `BeginCameraState(state)` | `player.camera.begin_state` | Acknowledgement |
| `EndCameraState(state)` | `player.camera.end_state` | Acknowledgement |
| `UpdateCameraState(state)` | `player.camera.update_state` | `CameraState?` |
| `SetFreeRotationMode(enabled, modifyRotation)` | `player.camera.set_free_rotation` | Acknowledgement |
| `HandleCameraLookInput(x, y)` | `player.camera.handle_look_input` | Acknowledgement |
| `ProcessCameraWeaponDrawnChange(drawn)` | `player.camera.process_weapon_drawn_change` | Acknowledgement |
| `UpdateCameraRotation` | `player.camera.update_rotation` | Acknowledgement |

The SDK accepts finite FOV values strictly between 0 and 180 degrees. A
camera root must resolve to a loaded reference with a scene node. Furniture
mode also checks the base type. The SDK checks plugin ownership, and native
code validates the form ID, current world session and target before use.

Pushing requires a populated slot and an active state. Popping an empty
stack returns null. Both commands copy the ID of the state returned by
the engine. Avoid popping transitions owned by other systems.

Use `SetCameraState` for a state change. `BeginCameraState`, `EndCameraState`
and `UpdateCameraState` directly invoke lifecycle callbacks. They check the
expected active state to reject stale requests. Repeating a callback can
duplicate side effects. A state update returns the proposed next ID, if
any, and leaves the decision to apply it to the caller. `UpdateCamera`
runs the entire camera update and requires a root and an active state.

Third-person commands require an active third-person camera. Look input
must contain two finite components. The drawn-state command forwards the
notification to the camera. All changes affect the shared camera. Plugins
are responsible for coordinating and restoring changes they own.

## Native camera buffers

[Camera archive functions](../native/src/modules/player/camera_archive.h)
are available to native modules with a valid engine-supplied form buffer.

| Function | Engine callback | Borrowed argument |
| --- | --- | --- |
| `SaveCameraState` | `TESCameraState::SaveGame` | `BGSSaveFormBuffer&` |
| `LoadCameraState` | `TESCameraState::LoadGame` | `BGSLoadFormBuffer&` |
| `RevertCameraState` | `TESCameraState::Revert` | `BGSLoadFormBuffer&` |

Each function takes a camera state ID first and resolves a populated slot
on the game thread. Call it synchronously within the matching engine
serialization context. The engine owns the buffer and its current position.
CommonLibF4 only forward declares these types. F4Forge provides no managed
buffer constructors, raw pointer routes or automatic save hooks. The
adapters do not run during ordinary F4SE co-save processing.

## Verification

```powershell
xmake f -P native/src/tests/game -m releasedbg -y
xmake -P native/src/tests/game -j 2
xmake run -P native/src/tests/game -a
dotnet test tests/dotnet/F4Forge.Net.Tests/F4Forge.Net.Tests.csproj -c Release
dotnet build tests/game/F4Forge.GameTests -c Release
```

The standalone tests exercise the production routes with test doubles,
including invalid slots, missing targets, session checks, buffer forwarding
and route cleanup. Managed tests exercise serialization and plugin ownership.
Run the read-only `PlayerCamera` in-game suite in a loaded world with a
stable first- or third-person view. Live camera transitions and engine
serialization require separate in-game verification.
