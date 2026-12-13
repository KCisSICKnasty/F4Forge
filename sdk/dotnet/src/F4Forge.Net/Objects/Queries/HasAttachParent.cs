using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Checks an attach point on an object modification.</summary>
public sealed record HasAttachParent(Form Form, Keyword Keyword) : FormPairOperation(Form, Keyword), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.has_attach_parent";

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
