using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests immediate placement on the actor's existing mount.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record PlaceActorOnMount(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.place_on_mount";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
