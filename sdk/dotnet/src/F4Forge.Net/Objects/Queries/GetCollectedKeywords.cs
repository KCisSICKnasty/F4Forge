using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Collects all engine keywords for the record or reference base, without an instance override.</summary>
public sealed record GetCollectedKeywords(Form Form) : FormOperation(Form), IQuery<IReadOnlyList<uint>>
{
    /// <inheritdoc />
    public override string MethodName => "forms.collected_keywords";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
