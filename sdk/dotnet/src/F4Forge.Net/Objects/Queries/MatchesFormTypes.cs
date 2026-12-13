using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Checks one or two native type IDs. Exclude requires neither type to match.</summary>
public sealed record MatchesFormTypes(Form Form, byte First, byte? Second = null, bool Exclude = false) : FormOperation(Form), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.matches_types";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, First, Second, Exclude };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(First, (byte)158);
        if (Second is > 158)
        {
            throw new ArgumentOutOfRangeException(nameof(Second));
        }
    }
}
