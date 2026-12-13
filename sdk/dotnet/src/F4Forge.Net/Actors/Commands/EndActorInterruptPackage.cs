using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests the end of the active interrupt package.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="NotRunOnceDialogue">Pass the engine flag that skips ending run-once dialogue.</param>
public sealed record EndActorInterruptPackage(Actor Actor, bool NotRunOnceDialogue)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.end_interrupt_package";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, NotRunOnceDialogue };
}
