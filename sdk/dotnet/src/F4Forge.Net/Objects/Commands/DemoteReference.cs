using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Releases dynamic persistence for the same owner. Actors require explicit opt-in.</summary>
public sealed record DemoteReference(Reference Target, Form Other, bool AllowActors = false) : FormPairOperation(Target, Other), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.demote_reference";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, OtherId = Related.FormId, OtherSession = Related.Session, AllowActors };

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
