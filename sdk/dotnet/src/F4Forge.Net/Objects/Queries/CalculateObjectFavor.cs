using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Gets the engine refusal code for a bound object, actor and target reference.</summary>
public sealed record CalculateObjectFavor(Form Form, Actor Actor, Reference Target,
    bool Owned, float MoralityMultiplier) : FormOperation(Form), IQuery<int>
{
    /// <inheritdoc />
    public override string MethodName => "forms.favor";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        ActorId = Actor.FormId,
        TargetId = Target.FormId,
        Owned,
        MoralityMultiplier
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Actor);
        ArgumentNullException.ThrowIfNull(Target);
        if (Form.Session == 0 || Actor.Session != Form.Session || Target.Session != Form.Session
            || !ReferenceEquals(Actor.Messages, messages) || !ReferenceEquals(Target.Messages, messages))
        {
            throw new ArgumentException("All participants must belong to this plugin and session.");
        }
        if (!float.IsFinite(MoralityMultiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(MoralityMultiplier));
        }
    }
}
