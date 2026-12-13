using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Returns object properties or null if the form is not a TESObject.</summary>
public sealed record GetObjectState(Form Form) : FormOperation(Form), IQuery<ObjectState?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.object_state";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
