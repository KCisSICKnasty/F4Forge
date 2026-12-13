using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the raw character controller flags, or null when there is no controller.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record GetActorControllerFlags(Actor Actor) : ActorQuery<uint?>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_controller_flags";
}
