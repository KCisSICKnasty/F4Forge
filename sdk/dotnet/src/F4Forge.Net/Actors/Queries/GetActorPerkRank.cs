using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the raw perk rank reported by the engine.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Perk">The perk definition.</param>
public sealed record GetActorPerkRank(Actor Actor, Perk Perk)
    : ActorOperation(Actor), IQuery<byte>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_perk_rank";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        PerkFormId = Perk.FormId,
        PerkSession = Perk.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Perk, nameof(Perk));
    }
}
