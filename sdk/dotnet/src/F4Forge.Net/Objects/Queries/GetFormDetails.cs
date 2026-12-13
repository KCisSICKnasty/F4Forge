using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the engine diagnostic string for the form.</summary>
public sealed record GetFormDetails(Form Form) : FormOperation(Form), IQuery<string>
{
    /// <inheritdoc />
    public override string MethodName => "forms.details";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
