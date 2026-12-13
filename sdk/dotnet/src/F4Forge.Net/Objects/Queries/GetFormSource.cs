using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the first, last, description and revert files and the origin-local ID.</summary>
public sealed record GetFormSource(Form Form) : FormOperation(Form), IQuery<FormSource>
{
    /// <inheritdoc />
    public override string MethodName => "forms.source";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
