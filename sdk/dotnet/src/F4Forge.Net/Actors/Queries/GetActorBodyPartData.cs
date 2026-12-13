using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Resolves the actor's body part definition, if available.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record GetActorBodyPartData(Actor Actor)
    : ActorQuery<FormSnapshot?>(Actor), IFormQuery<BodyPartData>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_body_part_data";
}
