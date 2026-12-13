using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Compares one type on two distinct lists. Missing entries yield null.</summary>
public sealed record CompareReferenceExtra(Reference Left, Reference Right, byte TypeId) : FormPairOperation(Left, Right), IQuery<ExtraComparison?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.compare_extra";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        OtherId = Related.FormId,
        OtherSession = Related.Session,
        TypeId
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Form, Left) || !ReferenceEquals(Related, Right))
        {
            throw new ArgumentException("The references must match the validated identities.");
        }
        ArgumentOutOfRangeException.ThrowIfZero(TypeId);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(TypeId, (byte)213);
    }
}
