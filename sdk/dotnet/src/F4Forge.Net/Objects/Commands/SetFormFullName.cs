using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Changes a shared record with a full name component and returns its current name.</summary>
public sealed record SetFormFullName(Form Form, string Name) : FormOperation(Form), ICommand<string>
{
    /// <inheritdoc />
    public override string MethodName => "forms.set_full_name";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Name };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Name);
        if (Name.Contains('\0') || System.Text.Encoding.UTF8.GetByteCount(Name) > 4096)
        {
            throw new ArgumentException("A name must fit in 4096 UTF-8 bytes and contain no nulls.", nameof(Name));
        }
    }
}
