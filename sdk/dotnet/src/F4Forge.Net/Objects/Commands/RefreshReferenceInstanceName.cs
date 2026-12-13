using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Rebuilds the display name if the reference has matching modification and instance data.</summary>
public sealed record RefreshReferenceInstanceName(Reference Reference) : FormOperation(Reference), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.refresh_instance_name";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Form, Reference))
        {
            throw new ArgumentException("The reference must match the validated form.");
        }
    }
}
