using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Resolves the object referenced by a DFOB record.</summary>
public sealed record ResolveDefaultObject<TForm>(Form Form) : FormOperation(Form), IFormQuery<TForm>
    where TForm : Form, IFormType<TForm>
{
    /// <inheritdoc />
    public override string MethodName => "forms.resolve_default";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
