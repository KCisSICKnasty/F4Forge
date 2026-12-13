using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Drops compatible stacks in selection order. Returns the created reference ID when available.</summary>
/// <param name="Actor">Owner of every selected stack.</param>
/// <param name="Items">Distinct stacks of a single base item.</param>
/// <param name="Count">Total number to drop across the selection.</param>
/// <param name="Position">Optional world position.</param>
/// <param name="Rotation">Optional rotation in engine units.</param>
public sealed record DropActorItems(
    Actor Actor,
    IReadOnlyList<InventoryItemInstance> Items,
    int Count,
    Position? Position = null,
    Position? Rotation = null) : ActorOperation(Actor), ICommand<uint?>
{
    /// <inheritdoc />
    public override string MethodName => "actors.drop_items";

    /// <inheritdoc />
    public override object Arguments
    {
        get
        {
            // Validate the same snapshot we serialize, even when the caller supplied a mutable list.
            var selection = Items.ToArray();
            ValidateSelection(selection);
            return new
            {
                Actor.FormId,
                Actor.Session,
                Items = selection.Select(item => new { item.ItemFormId, item.StackIndex, item.Fingerprint }).ToArray(),
                Count,
                Position,
                Rotation
            };
        }
    }

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Items);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
        ValidateSelection(Items);
        if (Position is { } position)
        {
            SpatialArguments.RequireFinite(position, nameof(Position));
        }
        if (Rotation is { } rotation)
        {
            SpatialArguments.RequireFinite(rotation, nameof(Rotation));
        }
    }

    private void ValidateSelection(IReadOnlyList<InventoryItemInstance> selection)
    {
        if (selection.Count == 0)
        {
            throw new ArgumentException("Select at least one stack.", nameof(Items));
        }
        var indices = new HashSet<uint>();
        foreach (var item in selection)
        {
            ArgumentNullException.ThrowIfNull(item);
            ProgressionArguments.RequireRelatedForm(Actor, item.Owner, nameof(Items));
            if (item.Owner.FormId != Actor.FormId || item.ItemFormId == 0 ||
                item.ItemFormId != selection[0].ItemFormId || !indices.Add(item.StackIndex))
            {
                throw new ArgumentException("Select distinct stacks of one item owned by the actor.", nameof(Items));
            }
        }
    }
}
