using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Requests a field of view for the world camera.</summary>
/// <param name="Degrees">Finite angle greater than 0 and less than 180 degrees.</param>
public sealed record SetCameraFov(float Degrees) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.set_fov";

    /// <inheritdoc />
    public object Arguments => new { Degrees };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        if (!float.IsFinite(Degrees) || Degrees is <= 0 or >= 180)
        {
            throw new ArgumentOutOfRangeException(nameof(Degrees));
        }
    }
}
