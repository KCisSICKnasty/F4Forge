using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Validates the target of an actor operation with custom arguments.</summary>
/// <param name="Actor">The actor in the calling plugin's scope.</param>
public abstract record ActorOperation(Actor Actor) : FormOperation(Actor)
{
    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Actor, Form))
        {
            throw new ArgumentException("The actor must match the operation's form identity.", nameof(Actor));
        }
    }
}
