using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Calculates the world position of a line-of-sight sample.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Location">The sample location.</param>
public sealed record GetActorLineOfSightPosition(Actor Actor, ActorLineOfSightLocation Location)
    : ActorOperation(Actor), IQuery<Position>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_line_of_sight_position";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Location };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!Enum.IsDefined(Location))
        {
            throw new ArgumentOutOfRangeException(nameof(Location));
        }
    }
}
