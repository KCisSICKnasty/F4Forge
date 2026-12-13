using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Resolves the current mount, if any.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record GetActorMount(Actor Actor)
    : ActorQuery<FormSnapshot?>(Actor), IFormQuery<Actor>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_mount";
}
