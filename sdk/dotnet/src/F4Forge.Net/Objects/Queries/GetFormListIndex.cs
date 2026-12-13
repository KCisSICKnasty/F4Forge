using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Returns the engine index with script entries first. Page enumeration uses the opposite order.</summary>
public sealed record GetFormListIndex(FormList List, Form Item) : FormPairOperation(List, Item), IQuery<uint?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.list_index";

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
        if (!ReferenceEquals(List, Form) || !ReferenceEquals(Item, Related))
        {
            throw new ArgumentException("The supplied forms must match the validated identities.");
        }
    }
}
