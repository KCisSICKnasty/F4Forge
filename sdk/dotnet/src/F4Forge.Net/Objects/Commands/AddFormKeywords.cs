using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Adds missing direct keywords and returns the resulting slot count.</summary>
public sealed record AddFormKeywords : KeywordBatchOperation, ICommand<uint>
{
    /// <summary>Accepts up to 256 distinct keywords from the same plugin and session.</summary>
    public AddFormKeywords(Form form, IReadOnlyList<Keyword> keywords) : base(form, keywords)
    {
    }

    /// <inheritdoc />
    public override string MethodName => "forms.add_keywords";
}
