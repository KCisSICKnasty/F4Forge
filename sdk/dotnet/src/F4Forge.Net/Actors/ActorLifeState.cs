namespace F4Forge.Net.Actors;

/// <summary>Life state copied from the engine. Most states are controlled by the engine alone.</summary>
public enum ActorLifeState
{
    /// <summary>Alive.</summary>
    Alive = 0,

    /// <summary>Death is in progress.</summary>
    Dying = 1,

    /// <summary>Dead.</summary>
    Dead = 2,

    /// <summary>Unconscious.</summary>
    Unconscious = 3,

    /// <summary>Reanimation state.</summary>
    Reanimate = 4,

    /// <summary>Recycling state.</summary>
    Recycle = 5,

    /// <summary>Restrained.</summary>
    Restrained = 6,

    /// <summary>An essential actor is down.</summary>
    EssentialDown = 7,

    /// <summary>Bleeding out.</summary>
    Bleedout = 8
}
