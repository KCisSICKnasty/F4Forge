using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Reports trespassing to the engine.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Property">The affected reference.</param>
/// <param name="Owner">The owning faction or NPC definition.</param>
/// <param name="Crime">Signed engine crime argument.</param>
public sealed record RaiseActorTrespassAlarm(Actor Actor, Reference Property, Form Owner, int Crime)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.raise_trespass_alarm";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        PropertyFormId = Property.FormId,
        PropertySession = Property.Session,
        OwnerFormId = Owner.FormId,
        OwnerSession = Owner.Session,
        Crime
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Property, nameof(Property));
        ProgressionArguments.RequireRelatedForm(Actor, Owner, nameof(Owner));
        if (!Faction.Matches(Owner.Snapshot) && !Npc.Matches(Owner.Snapshot))
        {
            throw new ArgumentException("Expected a faction or NPC owner.", nameof(Owner));
        }
    }
}
