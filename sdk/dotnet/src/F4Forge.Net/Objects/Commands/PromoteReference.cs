using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Requests dynamic persistence of a reference for the supplied owner.</summary>
public sealed record PromoteReference(Reference Reference, Form Owner) : FormPairOperation(Reference, Owner), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.promote_reference";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        OtherId = Related.FormId,
        OtherSession = Related.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Reference, Form) || !ReferenceEquals(Owner, Related))
        {
            throw new ArgumentException("The supplied forms must match the validated identities.");
        }
    }
}
