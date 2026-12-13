using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Creates and releases a temporary instance, returning its values or null when unavailable.</summary>
public sealed record PreviewObjectInstance(Form Form) : FormOperation(Form), ICommand<BaseInstanceData?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.preview_instance";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
