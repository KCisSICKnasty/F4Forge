using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Finds the closest bone on loaded actor 3D and copies its name and world position.</summary>
/// <param name="Actor">The actor to query.</param>
/// <param name="ImpactLocation">World-space point near the actor.</param>
/// <param name="MovementDirection">Nonzero movement direction with a finite, normal squared length.</param>
public sealed record GetActorClosestBone(Actor Actor, Position ImpactLocation, Direction MovementDirection)
    : ActorOperation(Actor), IQuery<ActorBone?>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_closest_bone";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, ImpactLocation, MovementDirection };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        SpatialArguments.RequireFinite(ImpactLocation, nameof(ImpactLocation));
        var (x, y, z) = MovementDirection;
        var squared = x * x + y * y + z * z;
        if (!float.IsNormal(squared))
        {
            throw new ArgumentOutOfRangeException(nameof(MovementDirection), "Expected a usable movement direction.");
        }
    }
}
