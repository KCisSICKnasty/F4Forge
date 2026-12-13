using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Removes matching direct keywords and returns the resulting slot count.</summary>
public sealed record RemoveFormKeywords : KeywordBatchOperation, ICommand<uint>
{
    /// <summary>Accepts up to 256 distinct keywords from the same plugin and session.</summary>
    public RemoveFormKeywords(Form form, IReadOnlyList<Keyword> keywords) : base(form, keywords)
    {
    }

    /// <inheritdoc />
    public override string MethodName => "forms.remove_keywords";
}
