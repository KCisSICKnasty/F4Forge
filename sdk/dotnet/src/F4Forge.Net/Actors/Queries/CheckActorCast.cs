using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks casting eligibility without casting the item.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Item">The magic item to check.</param>
/// <param name="DualCast">Whether to test a dual cast.</param>
public sealed record CheckActorCast(Actor Actor, MagicItem Item, bool DualCast = false)
    : ActorOperation(Actor), IQuery<ActorCastResult>
{
    /// <inheritdoc />
    public override string MethodName => "actors.check_cast";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        ItemFormId = Item.FormId,
        ItemSession = Item.Session,
        DualCast
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Item, nameof(Item));
    }
}
