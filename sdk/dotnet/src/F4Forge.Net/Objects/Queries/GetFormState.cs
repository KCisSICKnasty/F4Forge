using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads current flags and engine decisions for the base record without instance overrides.</summary>
public sealed record GetFormState(Form Form) : FormOperation(Form), IQuery<FormState>
{
    /// <inheritdoc />
    public override string MethodName => "forms.state";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
