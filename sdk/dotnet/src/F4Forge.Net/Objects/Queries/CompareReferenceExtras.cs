using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Returns the engine comparison result for distinct lists, or null if unavailable.</summary>
public sealed record CompareReferenceExtras(Reference Left, Reference Right) : FormPairOperation(Left, Right), IQuery<bool?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.compare_extras";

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
        if (!ReferenceEquals(Form, Left) || !ReferenceEquals(Related, Right))
        {
            throw new ArgumentException("The references must match the validated identities.");
        }
    }
}
