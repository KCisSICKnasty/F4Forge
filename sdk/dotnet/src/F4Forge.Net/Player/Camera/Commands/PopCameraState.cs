using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Pops the return stack, returning null for an empty stack or missing result.</summary>
public sealed record PopCameraState : ICommand<CameraState?>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.pop_state";

    /// <inheritdoc />
    public object? Arguments => null;
}
