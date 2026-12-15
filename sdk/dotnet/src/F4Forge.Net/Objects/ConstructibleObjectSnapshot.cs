namespace F4Forge.Net.Objects;

/// <summary>One recipe input and its required quantity.</summary>
public sealed record RecipeIngredientSnapshot(uint FormId, uint Count);

/// <summary>Copied recipe fields. IDs refer to the current game session.</summary>
public sealed record ConstructibleObjectSnapshot(uint CreatedItemId, uint BenchKeywordId,
    ushort Count, ushort WorkshopPriority, IReadOnlyList<RecipeIngredientSnapshot> RequiredItems);
