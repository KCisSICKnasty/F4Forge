using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads both eye angles in one engine call.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record GetActorEyeAngles(Actor Actor)
    : ActorQuery<ActorEyeAngles>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_eye_angles";
}
