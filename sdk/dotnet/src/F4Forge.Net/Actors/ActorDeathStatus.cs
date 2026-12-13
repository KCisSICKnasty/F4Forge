namespace F4Forge.Net.Actors;

/// <summary>Snapshot immediately after the engine processes a death request.</summary>
/// <param name="LifeState">The observed life state, which can still be Alive.</param>
/// <param name="Queued">Whether the current process still has a pending death job.</param>
public sealed record ActorDeathStatus(ActorLifeState LifeState, bool Queued);
