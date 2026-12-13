using F4Forge.Net.Messaging;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Looks up a KYWD record by its retained editor ID.</summary>
public sealed record KeywordByEditorId(string EditorId) : IFormQuery<Keyword>
{
    /// <inheritdoc />
    public string MethodName => "forms.keyword_by_editor_id";

    /// <inheritdoc />
    public object Arguments => new { EditorId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(EditorId);
        if (EditorId.Contains('\0') || System.Text.Encoding.UTF8.GetByteCount(EditorId) > 256)
        {
            throw new ArgumentException("A valid editor ID is required.", nameof(EditorId));
        }
    }
}
