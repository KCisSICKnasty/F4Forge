namespace F4Forge.Net.Actors;

/// <summary>Sex reported by the engine for an actor.</summary>
public enum ActorSex : uint
{
    /// <summary>Male.</summary>
    Male = 0,

    /// <summary>Female.</summary>
    Female = 1,

    /// <summary>The actor has no specified sex.</summary>
    None = uint.MaxValue
}
