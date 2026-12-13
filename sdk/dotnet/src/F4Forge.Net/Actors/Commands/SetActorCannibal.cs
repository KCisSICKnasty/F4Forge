using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a change and returns the effective cannibal flag. The engine can ignore the request.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Enabled">The requested flag value.</param>
public sealed record SetActorCannibal(Actor Actor, bool Enabled)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_cannibal";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Enabled };
}
