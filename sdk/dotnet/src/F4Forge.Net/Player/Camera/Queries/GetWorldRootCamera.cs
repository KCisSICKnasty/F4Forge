using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Copies the world camera position and clipping planes, or returns null if absent.</summary>
public sealed record GetWorldRootCamera : IQuery<WorldCameraSnapshot?>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.get_world_root";

    /// <inheritdoc />
    public object? Arguments => null;
}
