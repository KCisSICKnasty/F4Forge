using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Reads the active camera state's rotation quaternion.</summary>
public sealed record GetCameraRotation : IQuery<CameraRotation>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.get_rotation";

    /// <inheritdoc />
    public object? Arguments => null;
}
