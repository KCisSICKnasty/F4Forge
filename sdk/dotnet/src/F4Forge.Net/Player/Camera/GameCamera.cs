using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Camera.Commands;
using F4Forge.Net.Player.Camera.Queries;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Player.Camera;

/// <summary>Runs camera operations on the game thread for one plugin.</summary>
public sealed class GameCamera
{
    private readonly IMessageChannel _messages;
    private readonly GameThread _gameThread;

    /// <summary>Creates a facade scoped to the owning plugin.</summary>
    public GameCamera(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
        _gameThread = new GameThread(context);
    }

    /// <summary>Copies the world camera position and clipping planes, or returns null if absent.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<WorldCameraSnapshot?> GetWorldRootCameraAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetWorldRootCamera()), cancellationToken);

    /// <summary>Reads the player camera position, or null when the engine cannot supply it.</summary>
    /// <param name="addPlayerPosition">Whether to add the player position.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<Position?> GetCameraPositionAsync(bool addPlayerPosition = true,
        CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetCameraPosition(addPlayerPosition)), cancellationToken);

    /// <summary>Reads the active camera state, or null when inactive.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<CameraState?> GetCurrentCameraStateAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetCurrentCameraState()), cancellationToken);

    /// <summary>Inspects a camera state slot, returning null for an empty slot.</summary>
    /// <param name="state">The camera state slot.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<CameraStateSnapshot?> GetCameraStateAsync(CameraState state,
        CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetCameraState(state)), cancellationToken);

    /// <summary>Checks the engine's camera state predicate.</summary>
    /// <param name="state">The camera state slot.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> IsCameraStateAsync(CameraState state, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new IsCameraState(state)), cancellationToken);

    /// <summary>Reads the active camera state's translation.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<Position> GetCameraTranslationAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetCameraTranslation()), cancellationToken);

    /// <summary>Reads the active camera state's rotation quaternion.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<CameraRotation> GetCameraRotationAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetCameraRotation()), cancellationToken);

    /// <summary>Reads the third-person camera's free rotation flag.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> GetFreeRotationModeAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Query(new GetFreeRotationMode()), cancellationToken);

    /// <summary>Requests a field of view for the world camera.</summary>
    /// <param name="degrees">Finite angle greater than 0 and less than 180 degrees.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> SetCameraFovAsync(float degrees, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new SetCameraFov(degrees)), cancellationToken);

    /// <summary>Enables or disables the player camera.</summary>
    /// <param name="enabled">Requested enabled state.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> SetCameraEnabledAsync(bool enabled, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new SetCameraEnabled(enabled)), cancellationToken);

    /// <summary>Sets the player camera root to the loaded 3D node of a reference.</summary>
    /// <param name="target">Reference with a loaded scene node.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> SetCameraRootAsync(Reference target, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new SetCameraRoot(target)), cancellationToken);

    /// <summary>Runs one update of the player camera.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> UpdateCameraAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new UpdateCamera()), cancellationToken);

    /// <summary>Pushes a camera state and returns the engine's resulting state ID, if any.</summary>
    /// <param name="state">The camera state slot.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<CameraState?> PushCameraStateAsync(CameraState state,
        CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new PushCameraState(state)), cancellationToken);

    /// <summary>Pops the return stack, returning null for an empty stack or missing result.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<CameraState?> PopCameraStateAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new PopCameraState()), cancellationToken);

    /// <summary>Switches to a populated camera slot.</summary>
    /// <param name="state">The camera state slot.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> SetCameraStateAsync(CameraState state, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new SetCameraState(state)), cancellationToken);

    /// <summary>Starts furniture camera mode for a loaded furniture reference.</summary>
    /// <param name="furniture">Target furniture reference.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> StartFurnitureModeAsync(Reference furniture, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new StartFurnitureMode(furniture)), cancellationToken);

    /// <summary>Starts Pip-Boy camera mode.</summary>
    /// <param name="force">Whether to force the Pip-Boy mode camera.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> StartPipboyModeAsync(bool force, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new StartPipboyMode(force)), cancellationToken);

    /// <summary>Stops Pip-Boy camera mode.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> StopPipboyModeAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new StopPipboyMode()), cancellationToken);

    /// <summary>Toggles free camera mode.</summary>
    /// <param name="freezeTime">Whether to freeze time.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> ToggleFreeCameraModeAsync(bool freezeTime, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new ToggleFreeCameraMode(freezeTime)), cancellationToken);

    /// <summary>Calls Begin on the expected active state. Use only during a matching transition.</summary>
    /// <param name="state">Expected active camera state.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> BeginCameraStateAsync(CameraState state, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new BeginCameraState(state)), cancellationToken);

    /// <summary>Calls End on the expected active state. Use only during a matching transition.</summary>
    /// <param name="state">Expected active camera state.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> EndCameraStateAsync(CameraState state, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new EndCameraState(state)), cancellationToken);

    /// <summary>Updates the active state and returns the proposed next state, if any.</summary>
    /// <param name="state">Expected active camera state.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<CameraState?> UpdateCameraStateAsync(CameraState state,
        CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new UpdateCameraState(state)), cancellationToken);

    /// <summary>Changes rotation mode on the active third-person camera.</summary>
    /// <param name="enabled">Whether to enable free rotation.</param>
    /// <param name="modifyRotation">Whether to adjust the rotation.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> SetFreeRotationModeAsync(bool enabled, bool modifyRotation,
        CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new SetFreeRotationMode(enabled, modifyRotation)),
            cancellationToken);

    /// <summary>Passes a two-axis look input to the active third-person camera.</summary>
    /// <param name="x">Finite horizontal input.</param>
    /// <param name="y">Finite vertical input.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> HandleCameraLookInputAsync(float x, float y, CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new HandleCameraLookInput(x, y)), cancellationToken);

    /// <summary>Notifies the active third-person camera of a drawn-state change.</summary>
    /// <param name="drawn">The new drawn state.</param>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> ProcessCameraWeaponDrawnChangeAsync(bool drawn,
        CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new ProcessCameraWeaponDrawnChange(drawn)), cancellationToken);

    /// <summary>Refreshes rotation on the active third-person camera.</summary>
    /// <param name="cancellationToken">Cancels queued work before it starts.</param>
    public Task<bool> UpdateCameraRotationAsync(CancellationToken cancellationToken = default) =>
        _gameThread.RunAsync(() => _messages.Execute(new UpdateCameraRotation()), cancellationToken);
}
