using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the engine should update this character.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record ShouldUpdateActorCharacter(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.should_do_character_update";
}
