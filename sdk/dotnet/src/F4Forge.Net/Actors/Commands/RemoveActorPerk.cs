using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests removal of the given perk.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Perk">The perk definition.</param>
public sealed record RemoveActorPerk(Actor Actor, Perk Perk)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.remove_perk";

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
