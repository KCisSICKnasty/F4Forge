using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the actor's sex, including the unspecified value.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorSex(Actor Actor) : ActorQuery<ActorSex>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_sex";
}
