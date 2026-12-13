using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Evaluates a recipe, perk or magic effect list, an individual item or a list excluding one function.</summary>
public sealed record CheckFormConditions(Form Form, Reference Subject, Reference Target,
    ushort? ItemIndex = null, ushort? ExcludeFunction = null) : FormOperation(Form), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.check_conditions";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        SubjectId = Subject.FormId,
        TargetId = Target.FormId,
        ItemIndex,
        ExcludeFunction
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Subject);
        ArgumentNullException.ThrowIfNull(Target);
        if (!ReferenceEquals(Subject.Messages, messages) || !ReferenceEquals(Target.Messages, messages)
            || Form.Session == 0 || Subject.Session != Form.Session || Target.Session != Form.Session)
        {
            throw new ArgumentException("All forms must belong to the same plugin and session.");
        }
        if (ItemIndex.HasValue && ExcludeFunction.HasValue)
        {
            throw new ArgumentException("Function exclusion applies to a whole list only.");
        }
    }
}
