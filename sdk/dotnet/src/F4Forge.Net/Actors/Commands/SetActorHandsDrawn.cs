using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a draw or sheathe transition for a loaded actor.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Draw">True to draw, false to sheathe.</param>
public sealed record SetActorHandsDrawn(Actor Actor, bool Draw)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_hands_drawn";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        Draw
    };
}
