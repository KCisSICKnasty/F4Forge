using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Invokes the actor's skill-use handler. Some actor types ignore this call.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="ActorValue">The actor value definition.</param>
/// <param name="Amount">Finite amount of skill use.</param>
/// <param name="Source">Optional origin of the skill use.</param>
public sealed record UseActorSkill(Actor Actor, ActorValue ActorValue, float Amount, Form? Source = null)
    : ActorValueOperation(Actor, ActorValue), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.use_skill";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        ActorValueFormId = ActorValue.FormId,
        ActorValueSession = ActorValue.Session,
        Amount,
        SourceFormId = Source?.FormId,
        SourceSession = Source?.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireFinite(Amount, nameof(Amount));
        if (Source is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, Source, nameof(Source));
        }
    }
}
