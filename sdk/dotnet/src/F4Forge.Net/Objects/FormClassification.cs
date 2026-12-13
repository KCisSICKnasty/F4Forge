namespace F4Forge.Net.Objects;

/// <summary>Reads runtime type information and virtual type predicates.</summary>
public sealed record FormClassification(
    uint TypeCode,
    byte TypeId,
    bool IsActor,
    bool IsAlchemyItem,
    bool IsBoundObject,
    bool IsObject,
    bool IsMagicItem,
    bool IsWater,
    bool IsWeapon,
    bool IsPlayer,
    bool IsPlayerReference,
    bool IsReference,
    bool IsHeadingMarker,
    bool IsHeadtrackMarker,
    bool IsParentForm,
    bool IsParentFormTree);
