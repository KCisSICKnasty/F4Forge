using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Resolves a parsed text subtag in the context of a live form.</summary>
public sealed record GetFormSubTagText(Form Form, string Tag) : FormOperation(Form), IQuery<string?>
{
    /// <inheritdoc />
    public override string MethodName => "forms.subtag_text";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Tag };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentException.ThrowIfNullOrEmpty(Tag);
        if (Tag.Contains('\0') || System.Text.Encoding.UTF8.GetByteCount(Tag) > 256)
        {
            throw new ArgumentException("A valid text subtag is required.", nameof(Tag));
        }
    }
}
