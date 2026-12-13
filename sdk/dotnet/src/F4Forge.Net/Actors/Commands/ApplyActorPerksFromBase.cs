using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Asks the engine to apply perks from the actor's base definition.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record ApplyActorPerksFromBase(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.apply_perks_from_base";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
