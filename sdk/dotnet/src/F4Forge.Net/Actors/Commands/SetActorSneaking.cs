using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a sneaking transition and returns the engine's boolean result.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Sneaking">Whether to enter sneaking mode.</param>
public sealed record SetActorSneaking(Actor Actor, bool Sneaking)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_sneaking";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Sneaking };
}
