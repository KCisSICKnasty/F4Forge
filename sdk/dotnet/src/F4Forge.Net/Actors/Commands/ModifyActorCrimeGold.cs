using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Applies a signed change and returns the engine's unsigned result.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Faction">The faction to check or update.</param>
/// <param name="Violent">Selects violent crime gold when true.</param>
/// <param name="Delta">Signed change to the selected category.</param>
public sealed record ModifyActorCrimeGold(Actor Actor, Faction Faction, bool Violent, int Delta)
    : ActorOperation(Actor), ICommand<uint>
{
    /// <inheritdoc />
    public override string MethodName => "actors.modify_crime_gold";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        FactionFormId = Faction.FormId,
        FactionSession = Faction.Session,
        Violent,
        Delta
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Faction, nameof(Faction));
    }
}
