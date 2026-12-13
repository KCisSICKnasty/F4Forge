using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Adds an absent entry through the script list and reports whether it was added.</summary>
public sealed record AddFormListEntry(FormList Target, Form Other) : FormPairOperation(Target, Other), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.add_list_entry";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, OtherId = Related.FormId, OtherSession = Related.Session };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Target, Form) || !ReferenceEquals(Other, Related))
        {
            throw new ArgumentException("The supplied forms must match the validated identities.");
        }
    }
}
