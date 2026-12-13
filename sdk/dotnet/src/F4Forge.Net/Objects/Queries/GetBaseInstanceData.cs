using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads a bound object base instance, or null when the object supplies none.</summary>
public sealed record GetBaseInstanceData(Form Form) : FormOperation(Form), IQuery<BaseInstanceData?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.base_instance";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
