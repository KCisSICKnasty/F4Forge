using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a change and returns the effective vampire feed flag. The engine can ignore the request.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Enabled">The requested flag value.</param>
public sealed record SetActorVampireFeed(Actor Actor, bool Enabled)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_vampire_feed";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Enabled };
}
