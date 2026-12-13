namespace F4Forge.Net.Actors;

/// <summary>The engine's answer to a casting check.</summary>
/// <param name="CanCast">Whether the actor can cast the requested item.</param>
/// <param name="ReasonCode">Raw engine failure code, or null on success or when no reason was supplied.</param>
public sealed record ActorCastResult(bool CanCast, int? ReasonCode);
