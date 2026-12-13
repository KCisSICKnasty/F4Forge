using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Reads the active camera state, or null when inactive.</summary>
public sealed record GetCurrentCameraState : IQuery<CameraState?>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.get_current_state";

    /// <inheritdoc />
    public object? Arguments => null;
}
