using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Starts furniture camera mode for a loaded furniture reference.</summary>
/// <param name="Furniture">Target furniture reference.</param>
public sealed record StartFurnitureMode(Reference Furniture) : FormOperation(Furniture), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "player.camera.start_furniture";

    /// <inheritdoc />
    public override object Arguments => new { Furniture.FormId, Furniture.Session };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Furniture, Form))
        {
            throw new ArgumentException("The target must match the operation's form identity.", nameof(Furniture));
        }
    }
}
