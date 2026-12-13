namespace F4Forge.Net.Objects;

/// <summary>Copied text and engine byte lengths. Null means the component is absent.</summary>
public sealed record FormText(
    string FullName,
    uint? FullNameLength,
    string? Description,
    string EditorId,
    uint EditorIdLength,
    string ObjectTypeName);
