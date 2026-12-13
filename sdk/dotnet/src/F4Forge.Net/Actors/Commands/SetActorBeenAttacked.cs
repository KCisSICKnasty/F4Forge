using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a change and returns the effective attacked flag.</summary>
/// <param name="Actor">The actor to update.</param>
/// <param name="Attacked">The requested flag value.</param>
public sealed record SetActorBeenAttacked(Actor Actor, bool Attacked)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_been_attacked";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Attacked };
}
