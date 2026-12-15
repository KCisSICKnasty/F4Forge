namespace F4Forge.Net.Game.World;

/// <summary>A snapshot of the current world or the next world while in the main menu.</summary>
/// <param name="WorldId">Identifies a load attempt, independently of form session IDs.</param>
/// <param name="IsReady">Whether gameplay operations may currently begin.</param>
public sealed record WorldReadiness(ulong WorldId, bool IsReady);
