using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Returns the signed engine sort comparison of two forms.</summary>
public sealed record CompareForms(Form Form, Form Right) : FormPairOperation(Form, Right), IQuery<int>
{
    /// <inheritdoc />
    public override string MethodName => "forms.compare";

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
        if (!ReferenceEquals(Right, Related))
        {
            throw new ArgumentException("The related form must match the validated identity.");
        }
    }
}
