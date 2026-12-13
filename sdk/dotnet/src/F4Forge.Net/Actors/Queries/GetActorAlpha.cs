using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the actor's current opacity.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record GetActorAlpha(Actor Actor)
    : ActorQuery<float>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_alpha";
}
