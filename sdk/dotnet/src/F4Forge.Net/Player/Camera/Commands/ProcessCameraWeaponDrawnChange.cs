using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Notifies the active third-person camera of a drawn-state change.</summary>
/// <param name="Drawn">The new drawn state.</param>
public sealed record ProcessCameraWeaponDrawnChange(bool Drawn) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.process_weapon_drawn_change";

    /// <inheritdoc />
    public object Arguments => new { Drawn };
}
