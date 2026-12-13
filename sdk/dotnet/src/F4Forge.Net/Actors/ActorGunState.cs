namespace F4Forge.Net.Actors;

/// <summary>Gun animation states reported by the actor state machine.</summary>
public enum ActorGunState
{
    /// <summary>Drawn.</summary>
    Drawn = 0,

    /// <summary>Relaxed.</summary>
    Relaxed = 1,

    /// <summary>Blocked.</summary>
    Blocked = 2,

    /// <summary>Alert.</summary>
    Alert = 3,

    /// <summary>Reloading.</summary>
    Reloading = 4,

    /// <summary>Throwing.</summary>
    Throwing = 5,

    /// <summary>Sighted.</summary>
    Sighted = 6,

    /// <summary>Fire.</summary>
    Fire = 7,

    /// <summary>Fire sighted.</summary>
    FireSighted = 8
}
