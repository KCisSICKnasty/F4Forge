namespace F4Forge.Net.Objects;

/// <summary>How the SDK tracks a newly registered form.</summary>
public enum FormLifetime
{
    /// <summary>Track the declaration only in the current game session.</summary>
    Session,

    /// <summary>Remember the requested identity in the co-save for re-declaration after loading.</summary>
    Persistent
}
