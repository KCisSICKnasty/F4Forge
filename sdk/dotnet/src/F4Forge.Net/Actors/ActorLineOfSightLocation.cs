namespace F4Forge.Net.Actors;

/// <summary>Location on the actor sampled by the line-of-sight calculation.</summary>
public enum ActorLineOfSightLocation
{
    /// <summary>No specific body location.</summary>
    None = 0,

    /// <summary>The eye.</summary>
    Eye = 1,

    /// <summary>The head.</summary>
    Head = 2,

    /// <summary>The torso.</summary>
    Torso = 3,

    /// <summary>The feet.</summary>
    Feet = 4
}
