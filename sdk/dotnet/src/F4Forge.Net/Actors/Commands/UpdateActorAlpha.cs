using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Recomputes NPC opacity from the current effects and returns its effective value.</summary>
/// <param name="Actor">An active NPC with loaded 3D.</param>
public sealed record UpdateActorAlpha(Actor Actor)
    : ActorOperation(Actor), ICommand<float>
{
    /// <inheritdoc />
    public override string MethodName => "actors.update_alpha";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
