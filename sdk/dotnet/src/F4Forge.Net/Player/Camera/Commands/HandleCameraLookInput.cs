using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Passes a two-axis look input to the active third-person camera.</summary>
/// <param name="X">Finite horizontal input.</param>
/// <param name="Y">Finite vertical input.</param>
public sealed record HandleCameraLookInput(float X, float Y) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.handle_look_input";

    /// <inheritdoc />
    public object Arguments => new { X, Y };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        if (!float.IsFinite(X))
        {
            throw new ArgumentOutOfRangeException(nameof(X));
        }
        if (!float.IsFinite(Y))
        {
            throw new ArgumentOutOfRangeException(nameof(Y));
        }
    }
}
