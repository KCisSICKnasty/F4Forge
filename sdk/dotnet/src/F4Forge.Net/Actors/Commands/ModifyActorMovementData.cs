using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Adjusts copies of the movement and angle deltas for an active NPC without moving it.</summary>
/// <param name="Actor">An active NPC with loaded 3D.</param>
/// <param name="DeltaSeconds">Positive duration of the time step in seconds.</param>
/// <param name="MoveDelta">Proposed translation in game units.</param>
/// <param name="AngleDelta">Proposed rotation in radians.</param>
public sealed record ModifyActorMovementData(
    Actor Actor,
    float DeltaSeconds,
    Position MoveDelta,
    Position AngleDelta)
    : ActorOperation(Actor), ICommand<ActorMovementDelta>
{
    /// <inheritdoc />
    public override string MethodName => "actors.modify_movement_data";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, DeltaSeconds, MoveDelta, AngleDelta };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!float.IsFinite(DeltaSeconds) || DeltaSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(DeltaSeconds), "The movement time step must be positive and finite.");
        }
        SpatialArguments.RequireFinite(MoveDelta, nameof(MoveDelta));
        SpatialArguments.RequireFinite(AngleDelta, nameof(AngleDelta));
    }
}
