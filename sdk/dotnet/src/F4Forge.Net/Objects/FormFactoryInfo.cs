namespace F4Forge.Net.Objects;

/// <summary>Metadata of a registered form factory. No native pointer is retained.</summary>
public sealed record FormFactoryInfo(
    byte TypeId,
    string FormName,
    string? ObjectName,
    int ObjectType,
    int Category,
    bool HasPropertyBridge);
