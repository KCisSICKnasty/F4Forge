namespace F4Forge.Net.Actors;

/// <summary>A copied identity for one active entry in a perk definition.</summary>
/// <param name="PerkFormId">Runtime ID of the owning PERK form.</param>
/// <param name="Session">Game session in which the entry was resolved.</param>
/// <param name="Index">Zero-based index in that definition's entry array.</param>
public sealed record ActorPerkEntry(uint PerkFormId, ulong Session, int Index);
