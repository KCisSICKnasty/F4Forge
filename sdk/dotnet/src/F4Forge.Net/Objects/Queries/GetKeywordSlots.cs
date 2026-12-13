using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the direct slots of a record or reference base, including one zero-based slot.</summary>
public sealed record GetKeywordSlots(Form Form, uint Index = 0) : FormOperation(Form), IQuery<KeywordSlots>
{
    /// <inheritdoc />
    public override string MethodName => "forms.keyword_slots";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Index };
}
