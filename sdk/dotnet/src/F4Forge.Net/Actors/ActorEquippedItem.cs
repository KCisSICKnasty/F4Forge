using F4Forge.Net.Inventory;

namespace F4Forge.Net.Actors;

/// <summary>A snapshot of the item in an equipment slot.</summary>
/// <param name="ItemFormId">Runtime ID of the equipped base form.</param>
/// <param name="HasInstanceData">Whether the engine supplied instance data.</param>
/// <param name="Stack">The uniquely matched inventory stack, or null when no unique match exists.</param>
public sealed record ActorEquippedItem(uint ItemFormId, bool HasInstanceData, InventoryItemSnapshot? Stack);
