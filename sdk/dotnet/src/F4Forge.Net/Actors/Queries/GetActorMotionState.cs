using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the last animation graph movement decisions for an active actor.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorMotionState(Actor Actor) : ActorQuery<ActorMotionState>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_motion_state";
}
