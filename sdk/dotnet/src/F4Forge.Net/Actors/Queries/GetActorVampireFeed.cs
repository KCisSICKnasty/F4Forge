using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the actor's vampire feeding flag.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorVampireFeed(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_vampire_feed";
}
