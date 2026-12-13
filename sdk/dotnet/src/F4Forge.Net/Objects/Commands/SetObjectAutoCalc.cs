using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Requests automatic calculation on an object and returns its resulting state.</summary>
public sealed record SetObjectAutoCalc(Form Form, bool Enabled) : FormOperation(Form), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.set_auto_calc";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Enabled };
}
