using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Replaces all direct keywords and returns the resulting slot count.</summary>
public sealed record ReplaceFormKeywords : KeywordBatchOperation, ICommand<uint>
{
    /// <summary>Accepts up to 256 distinct keywords from the same plugin and session.</summary>
    public ReplaceFormKeywords(Form form, IReadOnlyList<Keyword> keywords) : base(form, keywords)
    {
    }

    /// <inheritdoc />
    public override string MethodName => "forms.replace_keywords";
}
