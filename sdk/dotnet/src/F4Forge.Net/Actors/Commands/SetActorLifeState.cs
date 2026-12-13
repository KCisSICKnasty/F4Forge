using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Changes a living NPC between Alive and either Unconscious or Restrained. Returns the observed state.</summary>
/// <param name="Actor">The actor to update.</param>
/// <param name="Expected">The required current life state.</param>
/// <param name="State">The requested life state.</param>
public sealed record SetActorLifeState(Actor Actor, ActorLifeState Expected, ActorLifeState State)
    : ActorOperation(Actor), ICommand<ActorLifeState>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_life_state";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Expected, State };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        var valid = Expected switch
        {
            ActorLifeState.Alive => State is ActorLifeState.Unconscious or ActorLifeState.Restrained,
            ActorLifeState.Unconscious or ActorLifeState.Restrained => State == ActorLifeState.Alive,
            _ => false
        };
        if (!valid)
        {
            throw new ArgumentException("Unsupported actor life state transition.", nameof(State));
        }
    }
}
