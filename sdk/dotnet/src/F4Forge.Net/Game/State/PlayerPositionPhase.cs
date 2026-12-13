namespace F4Forge.Net.Game.State;

/// <summary>Phases of the engine's player positioning sequence.</summary>
public enum PlayerPositionPhase
{
    /// <summary>Before the player is positioned.</summary>
    PrePosition = 0,

    /// <summary>Before the package update.</summary>
    PreUpdatePackages = 1,

    /// <summary>After the package update.</summary>
    PostUpdatePackages = 2,

    /// <summary>After the player is positioned.</summary>
    PostPosition = 3,

    /// <summary>At the end of the positioning sequence.</summary>
    Finish = 4
}
