using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Changes an animation state on a loaded actor.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="State">Requested animation state.</param>
/// <param name="Enabled">The engine's state toggle.</param>
public sealed record SetActorGunState(Actor Actor, ActorGunState State, bool Enabled = true)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_gun_state";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        State,
        Enabled
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!Enum.IsDefined(State))
        {
            throw new ArgumentOutOfRangeException(nameof(State));
        }
    }
}
