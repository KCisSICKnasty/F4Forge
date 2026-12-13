using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Sets the player camera root to the loaded 3D node of a reference.</summary>
/// <param name="Target">Reference with a loaded scene node.</param>
public sealed record SetCameraRoot(Reference Target) : FormOperation(Target), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "player.camera.set_root";

    /// <inheritdoc />
    public override object Arguments => new { Target.FormId, Target.Session };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Target, Form))
        {
            throw new ArgumentException("The target must match the operation's form identity.", nameof(Target));
        }
    }
}
