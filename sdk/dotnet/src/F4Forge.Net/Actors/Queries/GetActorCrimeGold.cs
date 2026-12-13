using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the total crime gold for a faction.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Faction">The faction to check or update.</param>
public sealed record GetActorCrimeGold(Actor Actor, Faction Faction)
    : ActorOperation(Actor), IQuery<uint>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_crime_gold";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        FactionFormId = Faction.FormId,
        FactionSession = Faction.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Faction, nameof(Faction));
    }
}
