using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Asks the parent form whether the given record type is a child.</summary>
public sealed record IsChildFormType(Form Form, byte TypeId) : FormOperation(Form), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.is_child_type";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, TypeId };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(TypeId, (byte)158);
    }
}
