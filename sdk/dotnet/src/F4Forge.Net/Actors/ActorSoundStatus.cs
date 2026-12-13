namespace F4Forge.Net.Actors;

/// <summary>Sound status at the point the engine returned from playback.</summary>
/// <param name="Valid">Whether the sound handle was valid.</param>
/// <param name="Playing">Whether playback was already active when checked.</param>
public sealed record ActorSoundStatus(bool Valid, bool Playing);
