using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Tests proximity using the engine's radius and height rules.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Point">The world position to test.</param>
/// <param name="Radius">Nonnegative distance in game units.</param>
/// <param name="ExpandRadius">Whether the engine should expand the test radius.</param>
/// <param name="AlwaysTestHeight">Whether to always include the height test.</param>
public sealed record IsActorAtPoint(
    Actor Actor,
    Position Point,
    float Radius,
    bool ExpandRadius = false,
    bool AlwaysTestHeight = false)
    : ActorOperation(Actor), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_at_point";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Point, Radius, ExpandRadius, AlwaysTestHeight };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        SpatialArguments.RequireFinite(Point, nameof(Point));
        SpatialArguments.RequireFinite(Radius, nameof(Radius));
        ArgumentOutOfRangeException.ThrowIfNegative(Radius);
    }
}
