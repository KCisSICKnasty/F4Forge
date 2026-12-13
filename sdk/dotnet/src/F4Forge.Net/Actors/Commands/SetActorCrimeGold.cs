using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Sets the specified crime gold category.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Faction">The faction to check or update.</param>
/// <param name="Violent">Selects violent crime gold when true.</param>
/// <param name="Amount">Amount in engine units.</param>
public sealed record SetActorCrimeGold(Actor Actor, Faction Faction, bool Violent, uint Amount)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_crime_gold";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        FactionFormId = Faction.FormId,
        FactionSession = Faction.Session,
        Violent,
        Amount
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Faction, nameof(Faction));
    }
}
