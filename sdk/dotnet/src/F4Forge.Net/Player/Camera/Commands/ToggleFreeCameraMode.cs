using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Toggles free camera mode.</summary>
/// <param name="FreezeTime">Whether to freeze time.</param>
public sealed record ToggleFreeCameraMode(bool FreezeTime) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.toggle_free";

    /// <inheritdoc />
    public object Arguments => new { FreezeTime };
}
