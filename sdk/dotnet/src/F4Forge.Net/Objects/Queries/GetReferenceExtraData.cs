using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the extra data of a live world reference.</summary>
public sealed record GetReferenceExtraData(Reference Reference) : FormOperation(Reference), IQuery<ReferenceExtraData>
{
    /// <inheritdoc />
    public override string MethodName => "forms.reference_extras";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Form, Reference))
        {
            throw new ArgumentException("The reference must match the validated form.");
        }
    }
}
