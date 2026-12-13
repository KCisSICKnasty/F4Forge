namespace F4Forge.Net.Actors;

/// <summary>Individual flags checked by the actor's 3D update query.</summary>
public enum Actor3DUpdateFlag
{
    /// <summary>Model.</summary>
    Model = 1 << 0,

    /// <summary>Skin.</summary>
    Skin = 1 << 1,

    /// <summary>Head.</summary>
    Head = 1 << 2,

    /// <summary>Face.</summary>
    Face = 1 << 3,

    /// <summary>Scale.</summary>
    Scale = 1 << 4,

    /// <summary>Skeleton.</summary>
    Skeleton = 1 << 5,

    /// <summary>Default initialization.</summary>
    InitDefault = 1 << 6,

    /// <summary>Sky cell skin.</summary>
    SkyCellSkin = 1 << 7,

    /// <summary>Havok physics.</summary>
    Havok = 1 << 8,

    /// <summary>Skip outfit addition.</summary>
    DontAddOutfit = 1 << 9,

    /// <summary>Keep the head.</summary>
    KeepHead = 1 << 10,

    /// <summary>Dismemberment.</summary>
    Dismemberment = 1 << 11
}
