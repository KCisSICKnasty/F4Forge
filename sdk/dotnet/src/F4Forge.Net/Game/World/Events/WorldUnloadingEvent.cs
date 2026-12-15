using F4Forge.Net.Events;

namespace F4Forge.Net.Game.World.Events;

/// <summary>Invalidates queued work for a world that ended or failed to load.</summary>
/// <param name="WorldId">The invalidated world.</param>
public sealed record WorldUnloadingEvent(ulong WorldId) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.world.unloading";
}
