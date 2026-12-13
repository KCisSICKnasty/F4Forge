using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the horizontal eye heading in engine angle units.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record GetActorEyeHeading(Actor Actor)
    : ActorQuery<float>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_eye_heading";
}
