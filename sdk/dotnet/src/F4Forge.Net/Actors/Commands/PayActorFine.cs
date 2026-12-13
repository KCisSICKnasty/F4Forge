using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests payment of the player's fine.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Faction">The faction to check or update.</param>
/// <param name="MoveToMarker">Whether to move to the faction marker.</param>
/// <param name="RemoveStolenItems">Whether to remove stolen items.</param>
public sealed record PayActorFine(Actor Actor, Faction Faction, bool MoveToMarker, bool RemoveStolenItems)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.pay_fine";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        FactionFormId = Faction.FormId,
        FactionSession = Faction.Session,
        MoveToMarker,
        RemoveStolenItems
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Faction, nameof(Faction));
    }
}
