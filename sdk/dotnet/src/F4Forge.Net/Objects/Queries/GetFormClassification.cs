using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads runtime type information and virtual type predicates.</summary>
public sealed record GetFormClassification(Form Form) : FormOperation(Form), IQuery<FormClassification>
{
    /// <inheritdoc />
    public override string MethodName => "forms.classification";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
