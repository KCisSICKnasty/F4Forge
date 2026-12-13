using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Invokes the engine's starting-position operation for this actor.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record SetActorStartingPosition(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_starting_position";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
