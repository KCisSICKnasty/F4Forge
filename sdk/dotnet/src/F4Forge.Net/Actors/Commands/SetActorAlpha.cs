using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a change to the actor's opacity.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Alpha">Opacity from zero to one.</param>
public sealed record SetActorAlpha(Actor Actor, float Alpha)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_alpha";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Alpha };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        SpatialArguments.RequireFinite(Alpha, nameof(Alpha));
        if (Alpha is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Alpha));
        }
    }
}
