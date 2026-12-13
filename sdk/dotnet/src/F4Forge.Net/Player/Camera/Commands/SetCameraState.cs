using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Switches to a populated camera slot.</summary>
/// <param name="State">The camera state slot.</param>
public sealed record SetCameraState(CameraState State) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.set_state";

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
