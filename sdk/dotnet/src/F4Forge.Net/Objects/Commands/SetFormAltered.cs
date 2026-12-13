using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Sets the shared record alteration flag and acknowledges dispatch.</summary>
public sealed record SetFormAltered(Form Form, bool Altered) : FormOperation(Form), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.set_altered";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Altered };
}
