namespace F4Forge.Net.Player.Camera;

/// <summary>Player camera slots in engine order.</summary>
public enum CameraState
{
    /// <summary>First person.</summary>
    FirstPerson = 0,

    /// <summary>Automatic vanity camera.</summary>
    AutoVanity = 1,

    /// <summary>VATS camera.</summary>
    Vats = 2,

    /// <summary>Free camera.</summary>
    Free = 3,

    /// <summary>Iron sights view.</summary>
    IronSights = 4,

    /// <summary>Player transition.</summary>
    PlayerTransition = 5,

    /// <summary>Tween camera.</summary>
    Tween = 6,

    /// <summary>Animated camera.</summary>
    Animated = 7,

    /// <summary>Third person.</summary>
    ThirdPerson = 8,

    /// <summary>Furniture view.</summary>
    Furniture = 9,

    /// <summary>Mounted camera.</summary>
    Mount = 10,

    /// <summary>Bleedout view.</summary>
    Bleedout = 11,

    /// <summary>Dialogue view.</summary>
    Dialogue = 12
}
