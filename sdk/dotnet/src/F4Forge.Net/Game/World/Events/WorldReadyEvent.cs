using F4Forge.Net.Events;

namespace F4Forge.Net.Game.World.Events;

/// <summary>Published on the game thread after world entry or a temporary loading screen.</summary>
/// <param name="WorldId">The world that can now accept gameplay operations.</param>
/// <param name="FirstEntry">True once per new game or successful save load.</param>
public sealed record WorldReadyEvent(ulong WorldId, bool FirstEntry) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.world.ready";
}
