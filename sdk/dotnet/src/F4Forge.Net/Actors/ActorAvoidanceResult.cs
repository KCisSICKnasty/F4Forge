namespace F4Forge.Net.Actors;

/// <summary>What the engine can confirm about an avoidance request.</summary>
public enum ActorAvoidanceResult
{
    /// <summary>The stock implementation ignores this setting.</summary>
    NoEffect = 0,

    /// <summary>The call returned without reporting the effective setting.</summary>
    Dispatched = 1
}
