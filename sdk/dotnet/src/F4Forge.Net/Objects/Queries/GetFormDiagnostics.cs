using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads a type label, engine flags, template count and sparse name.</summary>
public sealed record GetFormDiagnostics(Form Form) : FormOperation(Form), IQuery<FormDiagnostics>
{
    /// <inheritdoc />
    public override string MethodName => "forms.diagnostics";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
