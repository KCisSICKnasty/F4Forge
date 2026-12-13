using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Reads the active camera state's translation.</summary>
public sealed record GetCameraTranslation : IQuery<Position>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.get_translation";

    /// <inheritdoc />
    public object? Arguments => null;
}
