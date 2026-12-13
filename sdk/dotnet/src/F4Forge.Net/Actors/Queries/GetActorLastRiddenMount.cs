using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Resolves the last ridden mount, if still available.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record GetActorLastRiddenMount(Actor Actor)
    : ActorQuery<FormSnapshot?>(Actor), IFormQuery<Actor>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_last_ridden_mount";
}
