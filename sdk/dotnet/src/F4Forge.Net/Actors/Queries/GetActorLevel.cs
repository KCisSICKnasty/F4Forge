using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the actor's signed level.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorLevel(Actor Actor) : ActorQuery<short>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_level";
}
