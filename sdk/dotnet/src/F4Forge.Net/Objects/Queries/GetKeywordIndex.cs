using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Returns the direct keyword slot on a record or reference base.</summary>
public sealed record GetKeywordIndex(Form Form, Keyword Other) : FormPairOperation(Form, Other), IQuery<uint?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.keyword_index";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, OtherId = Related.FormId, OtherSession = Related.Session };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Other, Related))
        {
            throw new ArgumentException("The supplied forms must match the validated identities.");
        }
    }
}
