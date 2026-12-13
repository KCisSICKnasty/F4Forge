using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Changes rotation mode on the active third-person camera.</summary>
/// <param name="Enabled">Whether to enable free rotation.</param>
/// <param name="ModifyRotation">Whether to adjust the rotation.</param>
public sealed record SetFreeRotationMode(bool Enabled, bool ModifyRotation) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.set_free_rotation";

    /// <inheritdoc />
    public object Arguments => new { Enabled, ModifyRotation };
}
