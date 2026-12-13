using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the engine desirability for a user without instance overrides.</summary>
public sealed record GetFormDesirability(Form Form, Form User) : FormPairOperation(Form, User), IQuery<float>
{
    /// <inheritdoc />
    public override string MethodName => "forms.desirability";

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
        if (!ReferenceEquals(User, Related))
        {
            throw new ArgumentException("The related form must match the validated identity.");
        }
    }
}
