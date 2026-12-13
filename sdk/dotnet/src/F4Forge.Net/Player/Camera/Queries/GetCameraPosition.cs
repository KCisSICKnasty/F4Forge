using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Reads the player camera position, or null when the engine cannot supply it.</summary>
/// <param name="AddPlayerPosition">Whether to add the player position.</param>
public sealed record GetCameraPosition(bool AddPlayerPosition = true) : IQuery<Position?>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.get_position";

    /// <inheritdoc />
    public object Arguments => new { AddPlayerPosition };
}
