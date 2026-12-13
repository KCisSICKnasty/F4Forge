using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks membership in the given faction.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Faction">The faction to check or update.</param>
public sealed record IsActorInFaction(Actor Actor, Faction Faction)
    : ActorOperation(Actor), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.is_in_faction";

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
