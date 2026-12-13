using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Queries;

/// <summary>Inspects a camera state slot, returning null for an empty slot.</summary>
/// <param name="State">The camera state slot.</param>
public sealed record GetCameraState(CameraState State) : IQuery<CameraStateSnapshot?>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.get_state";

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
