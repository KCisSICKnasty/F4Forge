using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Encodes a form ID in a temporary numeric index and returns its decoded value and flags.</summary>
public sealed record GetFormNumericId(Form Form) : FormOperation(Form), IQuery<FormNumericId>
{
    /// <inheritdoc />
    public override string MethodName => "forms.numeric_id";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
