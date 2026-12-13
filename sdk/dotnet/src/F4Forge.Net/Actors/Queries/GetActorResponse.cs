using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Copies the actor's current response string.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record GetActorResponse(Actor Actor)
    : ActorQuery<string>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_response";
}
