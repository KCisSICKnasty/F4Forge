using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the current life state, including transitional states.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorLifeState(Actor Actor) : ActorQuery<ActorLifeState>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_life_state";
}
