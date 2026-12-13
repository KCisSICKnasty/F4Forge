using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Checks the engine's camera state predicate.</summary>
/// <param name="State">The camera state slot.</param>
public sealed record IsCameraState(CameraState State) : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.is_state";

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
