using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads localized text, including sparse names and optional descriptions.</summary>
public sealed record GetFormText(Form Form) : FormOperation(Form), IQuery<FormText>
{
    /// <inheritdoc />
    public override string MethodName => "forms.text";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
