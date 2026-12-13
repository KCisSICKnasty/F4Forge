using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Inspects preview and template components on the current form.</summary>
public sealed record GetFormComponents(Form Form) : FormOperation(Form), IQuery<FormComponents>
{
    /// <inheritdoc />
    public override string MethodName => "forms.components";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
