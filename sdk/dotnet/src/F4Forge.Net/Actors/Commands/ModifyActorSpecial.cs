using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Adjusts a base SPECIAL attribute through the engine's callback path and reads back the base value.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="ActorValue">The actor value definition.</param>
/// <param name="Delta">Finite signed change in actor value units.</param>
public sealed record ModifyActorSpecial(Actor Actor, ActorValue ActorValue, float Delta)
    : ActorValueOperation(Actor, ActorValue), ICommand<float>
{
    /// <inheritdoc />
    public override string MethodName => "actors.modify_special";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        ActorValueFormId = ActorValue.FormId,
        ActorValueSession = ActorValue.Session,
        Delta
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireFinite(Delta, nameof(Delta));
    }
}
