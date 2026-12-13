using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the engine's mobility impairment byte.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorMobilityCrippled(Actor Actor) : ActorQuery<byte>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_mobility_crippled";
}
