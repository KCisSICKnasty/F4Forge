using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Returns the engine index of a keyword in a typed group or null.</summary>
public sealed record GetTypedKeywordIndex(Form Form, byte Group) : FormOperation(Form), IQuery<ushort?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.typed_keyword_index";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Group };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Group, (byte)18);
    }
}
