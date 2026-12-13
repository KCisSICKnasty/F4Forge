using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Reads an equipment slot of a scoped actor.</summary>
/// <param name="Actor">Actor whose equipment is inspected.</param>
/// <param name="EquipIndex">Engine equipment key. The all-ones sentinel is invalid.</param>
/// <typeparam name="TResult">The copied result.</typeparam>
public abstract record ActorSlotQuery<TResult>(Actor Actor, uint EquipIndex) : ActorOperation(Actor), IQuery<TResult>
{
    /// <inheritdoc />
    public sealed override object Arguments => new { Actor.FormId, Actor.Session, EquipIndex };

    /// <inheritdoc />
    public sealed override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfEqual(EquipIndex, uint.MaxValue);
    }
}
