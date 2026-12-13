using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests an avoidance change. Stock actors on 1.11.240 ignore this request.</summary>
/// <param name="Actor">An active actor with a movement controller.</param>
/// <param name="Disabled">Whether to disable avoidance.</param>
public sealed record SetActorAvoidanceDisabled(Actor Actor, bool Disabled)
    : ActorOperation(Actor), ICommand<ActorAvoidanceResult>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_avoidance_disabled";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Disabled };
}
