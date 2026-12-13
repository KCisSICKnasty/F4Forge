using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Updates the active state and returns the proposed next state, if any.</summary>
/// <param name="State">Expected active camera state.</param>
public sealed record UpdateCameraState(CameraState State) : ICommand<CameraState?>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.update_state";

    /// <inheritdoc />
    public object Arguments => new { State };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        if (!Enum.IsDefined(State))
        {
            throw new ArgumentOutOfRangeException(nameof(State));
        }
    }
}
