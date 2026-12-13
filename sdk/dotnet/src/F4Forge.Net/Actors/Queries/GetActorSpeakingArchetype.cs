using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Resolves the current speaking animation keyword, if present.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record GetActorSpeakingArchetype(Actor Actor)
    : ActorQuery<FormSnapshot?>(Actor), IFormQuery<Keyword>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_speaking_archetype";
}
