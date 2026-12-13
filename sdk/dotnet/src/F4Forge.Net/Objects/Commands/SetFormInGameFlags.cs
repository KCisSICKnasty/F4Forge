using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Sets or clears runtime flag bits and returns the resulting mask.</summary>
public sealed record SetFormInGameFlags(Form Form, ushort Mask, bool Enabled) : FormOperation(Form), ICommand<ushort>
{
    /// <inheritdoc />
    public override string MethodName => "forms.set_in_game_flags";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Mask, Enabled };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfZero(Mask);
    }
}
