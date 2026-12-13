using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Adds or removes a direct keyword on the record or reference itself. Returns effective membership.</summary>
public sealed record SetFormKeyword(Form Form, Keyword Keyword, bool Present) : FormPairOperation(Form, Keyword), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.set_keyword";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        OtherId = Related.FormId,
        OtherSession = Related.Session,
        Present
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Keyword, Related))
        {
            throw new ArgumentException("The supplied forms must match the validated identities.");
        }
    }
}
