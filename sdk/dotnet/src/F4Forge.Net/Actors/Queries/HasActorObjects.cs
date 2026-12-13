using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks the engine package criteria and copies the resulting match type.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Item">The base item definition.</param>
/// <param name="ObjectType">Package object classification.</param>
/// <param name="Count">The requested item count.</param>
/// <param name="Id">Unsigned package identifier passed to the engine.</param>
/// <param name="MatchType">Initial value of the engine's match parameter.</param>
public sealed record HasActorObjects(
    Actor Actor,
    Form Item,
    PackageObjectType ObjectType,
    int Count,
    uint Id,
    PackageObjectType MatchType = PackageObjectType.None)
    : ActorOperation(Actor), IQuery<ActorObjectMatch>
{
    /// <inheritdoc />
    public override string MethodName => "actors.has_objects";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        ItemFormId = Item.FormId,
        ItemSession = Item.Session,
        ObjectType,
        Count,
        Id,
        MatchType
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Item, nameof(Item));
        if (!Enum.IsDefined(ObjectType))
        {
            throw new ArgumentOutOfRangeException(nameof(ObjectType));
        }
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
        if (!Enum.IsDefined(MatchType))
        {
            throw new ArgumentOutOfRangeException(nameof(MatchType));
        }
    }
}
