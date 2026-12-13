using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Clears attack states and returns true when the call completes.</summary>
/// <param name="Actor">The actor to update.</param>
public sealed record ClearActorAttackStates(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.clear_attack_states";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
