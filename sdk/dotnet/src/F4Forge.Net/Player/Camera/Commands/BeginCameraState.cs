using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Calls Begin on the expected active state. Use only during a matching transition.</summary>
/// <param name="State">Expected active camera state.</param>
public sealed record BeginCameraState(CameraState State) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.begin_state";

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
