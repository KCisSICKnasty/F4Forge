using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests that the player serve an active prison sentence.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record ServeActorPrisonTime(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.serve_prison_time";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
