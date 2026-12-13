using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests the exact engine perk rank. Read the rank again to verify the effect.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Perk">The perk definition.</param>
/// <param name="Rank">Explicit rank byte passed unchanged to the engine.</param>
public sealed record AddActorPerk(Actor Actor, Perk Perk, byte Rank)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.add_perk";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        PerkFormId = Perk.FormId,
        PerkSession = Perk.Session,
        Rank
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Perk, nameof(Perk));
    }
}
