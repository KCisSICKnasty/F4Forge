namespace F4Forge.Net.Game.State;

/// <summary>The notification decision returned by the engine event sink.</summary>
public enum EventNotifyControl
{
    /// <summary>The sink allows further notification.</summary>
    Continue = 0,

    /// <summary>The sink requests that notification stop.</summary>
    Stop = 1
}
