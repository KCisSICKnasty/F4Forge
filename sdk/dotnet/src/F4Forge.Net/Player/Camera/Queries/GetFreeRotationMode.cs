using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Reads the third-person camera's free rotation flag.</summary>
public sealed record GetFreeRotationMode : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.get_free_rotation";

    /// <inheritdoc />
    public object? Arguments => null;
}
