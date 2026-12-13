using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor should handle equipment changes immediately.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record ShouldActorHandleEquipNow(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.should_handle_equip_now";
}
