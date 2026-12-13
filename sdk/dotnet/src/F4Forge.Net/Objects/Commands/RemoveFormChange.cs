using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Removes the specified change mask and acknowledges dispatch.</summary>
public sealed record RemoveFormChange(Form Form, uint Mask) : FormOperation(Form), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.remove_change";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Mask };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfZero(Mask);
    }
}
