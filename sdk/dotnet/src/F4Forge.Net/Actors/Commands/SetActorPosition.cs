using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Sets the actor's world position.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Position">The destination in game units.</param>
/// <param name="UpdateCharacterController">Whether to update the character controller.</param>
public sealed record SetActorPosition(Actor Actor, Position Position, bool UpdateCharacterController = true)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_position";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Position, UpdateCharacterController };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        SpatialArguments.RequireFinite(Position, nameof(Position));
    }
}
