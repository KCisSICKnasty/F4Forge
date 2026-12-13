using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Matches direct keyword editor IDs on a record or reference base.</summary>
public sealed record HasKeywordText(Form Form, string Text, bool Substring = false) : FormOperation(Form), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.keyword_text";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Text, Substring };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentException.ThrowIfNullOrEmpty(Text);
        if (Text.Contains('\0') || System.Text.Encoding.UTF8.GetByteCount(Text) > 256)
        {
            throw new ArgumentException("A valid keyword editor ID is required.", nameof(Text));
        }
    }
}
