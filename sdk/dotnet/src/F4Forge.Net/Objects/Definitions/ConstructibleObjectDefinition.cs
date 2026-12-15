namespace F4Forge.Net.Objects.Definitions;

/// <summary>One input item or crafting component consumed per craft.</summary>
public sealed record RecipeIngredient(Form Item, int Count);

/// <summary>A COBJ recipe. Supply the output and workbench for new recipes.</summary>
public sealed record ConstructibleObjectDefinition : FormDefinition<ConstructibleObject>
{
    /// <summary>The item or object modification produced by this recipe.</summary>
    public Form? CreatedItem { get; init; }

    /// <summary>Keyword identifying the workbench.</summary>
    public Keyword? BenchKeyword { get; init; }

    /// <summary>Quantity produced per craft. Defaults to one on a new recipe.</summary>
    public ushort? Count { get; init; }

    /// <summary>Workshop ordering priority.</summary>
    public ushort? WorkshopPriority { get; init; }

    /// <summary>Omit to copy the source requirements. An empty list clears them.</summary>
    public IReadOnlyList<RecipeIngredient>? RequiredItems { get; init; }

    internal override string Signature => "COBJ";

    internal override object Fields => new
    {
        CreatedItemId = CreatedItem?.FormId,
        BenchKeywordId = BenchKeyword?.FormId,
        Count,
        WorkshopPriority,
        RequiredItems = RequiredItems?.Select(entry => new { entry.Item.FormId, entry.Count }).ToArray()
    };

    internal override IEnumerable<Form> References
    {
        get
        {
            if (CreatedItem is not null)
            {
                yield return CreatedItem;
            }
            if (BenchKeyword is not null)
            {
                yield return BenchKeyword;
            }
            if (RequiredItems is not null)
            {
                foreach (var ingredient in RequiredItems)
                {
                    yield return ingredient.Item;
                }
            }
        }
    }

    internal override void Validate()
    {
        base.Validate();
        if (Count == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Count));
        }
        if (RequiredItems is null)
        {
            return;
        }
        if (RequiredItems.Count > 256)
        {
            throw new ArgumentOutOfRangeException(nameof(RequiredItems));
        }
        var seen = new HashSet<uint>();
        foreach (var entry in RequiredItems)
        {
            ArgumentNullException.ThrowIfNull(entry);
            ArgumentNullException.ThrowIfNull(entry.Item);
            if (entry.Count <= 0 || !seen.Add(entry.Item.FormId))
            {
                throw new ArgumentException("Ingredients must be unique with positive counts.", nameof(RequiredItems));
            }
        }
    }
}
