using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the actor's visibility flags. This does not test line of sight.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record IsActorVisible(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_visible";
}
