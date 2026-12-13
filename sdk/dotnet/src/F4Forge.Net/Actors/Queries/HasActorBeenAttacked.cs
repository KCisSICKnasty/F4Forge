using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the actor's attacked flag.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record HasActorBeenAttacked(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.has_been_attacked";
}
