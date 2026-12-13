using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests prison processing for the player.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Faction">The faction to check or update.</param>
/// <param name="RemoveItems">Whether to remove items.</param>
/// <param name="RealJail">Passes the engine's real jail flag.</param>
public sealed record SendActorToPrison(Actor Actor, Faction Faction, bool RemoveItems, bool RealJail)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.send_to_prison";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        FactionFormId = Faction.FormId,
        FactionSession = Faction.Session,
        RemoveItems,
        RealJail
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Faction, nameof(Faction));
    }
}
