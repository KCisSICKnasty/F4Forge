using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the engine's speech completion flag.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record IsActorSpeakingDone(Actor Actor)
    : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_speaking_done";
}
