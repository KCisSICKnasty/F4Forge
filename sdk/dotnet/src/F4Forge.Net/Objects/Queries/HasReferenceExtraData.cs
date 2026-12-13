using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Checks one engine extra type on a live reference.</summary>
public sealed record HasReferenceExtraData(Reference Reference, byte TypeId) : FormOperation(Reference), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.has_reference_extra";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, TypeId };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Form, Reference))
        {
            throw new ArgumentException("The reference must match the validated form.");
        }
        ArgumentOutOfRangeException.ThrowIfGreaterThan(TypeId, (byte)213);
    }
}
