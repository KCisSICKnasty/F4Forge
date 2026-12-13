using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Adds a valid attach point to an object modification. Returns false for a duplicate.</summary>
public sealed record AddAttachParent(Form Form, Keyword Keyword) : FormPairOperation(Form, Keyword), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.add_attach_parent";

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
        if (!ReferenceEquals(Keyword, Related))
        {
            throw new ArgumentException("The related form must match the validated identity.");
        }
    }
}
