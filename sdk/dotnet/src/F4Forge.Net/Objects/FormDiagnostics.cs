namespace F4Forge.Net.Objects;

/// <summary>Live diagnostics including temporary native references held during the call.</summary>
public sealed record FormDiagnostics(
    string Signature,
    string Label,
    uint ReferenceCount,
    bool IsReference,
    bool DeleteFlag,
    ushort InGameFlags,
    uint? TemplateCount,
    string? SparseName);
