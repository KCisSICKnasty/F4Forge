using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Pushes a camera state and returns the engine's resulting state ID, if any.</summary>
/// <param name="State">The camera state slot.</param>
public sealed record PushCameraState(CameraState State) : ICommand<CameraState?>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.push_state";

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
