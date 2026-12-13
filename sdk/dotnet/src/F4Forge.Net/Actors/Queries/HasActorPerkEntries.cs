using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor has entries for this perk entry point.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="EntryPoint">The perk entry point to inspect.</param>
public sealed record HasActorPerkEntries(Actor Actor, PerkEntryPoint EntryPoint)
    : ActorOperation(Actor), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.has_perk_entries";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, EntryPoint };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireEntryPoint(EntryPoint);
    }
}
