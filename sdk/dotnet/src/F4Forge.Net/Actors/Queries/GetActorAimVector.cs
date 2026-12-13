using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the aiming direction of the actor.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record GetActorAimVector(Actor Actor)
    : ActorQuery<Direction>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_aim_vector";
}
