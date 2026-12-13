namespace F4Forge.Net.Objects;

/// <summary>Component signatures and optional preview transform form ID.</summary>
public sealed record FormComponents(
    uint ComponentType,
    uint? PreviewComponentType,
    uint? TransformId,
    bool HasObjectTemplate);
