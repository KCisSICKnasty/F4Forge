namespace F4Forge.Net.Actors;

/// <summary>Snapshot of the character controller collision filter.</summary>
/// <param name="Raw">All 32 filter bits, including unassigned bits.</param>
public sealed record ActorCollisionFilter(uint Raw)
{
    /// <summary>The engine COL_LAYER code.</summary>
    public byte Layer => (byte)(Raw & 0x7F);

    /// <summary>The engine BIPED_PART code.</summary>
    public byte BipedPart => (byte)((Raw >> 8) & 0x1F);

    /// <summary>Whether the no-collision flag is set.</summary>
    public bool NoCollision => (Raw & (1u << 14)) != 0;

    /// <summary>Whether this filter belongs to a linked group.</summary>
    public bool LinkedGroup => (Raw & (1u << 15)) != 0;

    /// <summary>The group in this filter. A rider's current group can come from its mount.</summary>
    public ushort SystemGroup => (ushort)(Raw >> 16);
}
