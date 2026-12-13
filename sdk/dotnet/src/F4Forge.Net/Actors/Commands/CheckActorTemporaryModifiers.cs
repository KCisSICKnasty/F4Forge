using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Asks the engine to process temporary modifiers.</summary>
/// <param name="Actor">The target actor.</param>
public sealed record CheckActorTemporaryModifiers(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.check_temporary_modifiers";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
