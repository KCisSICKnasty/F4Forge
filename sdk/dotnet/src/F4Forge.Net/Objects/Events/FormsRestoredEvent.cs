using F4Forge.Net.Events;

namespace F4Forge.Net.Objects.Events;

/// <summary>Sent on the game thread after replaying the co-save and reconciling inventory.</summary>
/// <param name="Session">Current game session.</param>
/// <param name="Restored">Number of successfully registered forms.</param>
public sealed record FormsRestoredEvent(ulong Session, int Restored) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.forms.restored";
}
