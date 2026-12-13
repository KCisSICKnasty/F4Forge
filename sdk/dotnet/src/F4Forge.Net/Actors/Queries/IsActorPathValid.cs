using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor's current path is valid.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record IsActorPathValid(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_path_valid";
}
