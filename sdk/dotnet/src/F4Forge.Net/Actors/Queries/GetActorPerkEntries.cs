using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Copies entries in engine visit order for the selected entry point.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="EntryPoint">The perk entry point to inspect.</param>
public sealed record GetActorPerkEntries(Actor Actor, PerkEntryPoint EntryPoint)
    : ActorOperation(Actor), IQuery<ActorPerkEntry[]>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_perk_entries";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, EntryPoint };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireEntryPoint(EntryPoint);
    }
}
