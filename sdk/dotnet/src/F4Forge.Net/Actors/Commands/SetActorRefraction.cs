using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Sets refraction on the actor's loaded 3D.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Enabled">Whether to enable refraction.</param>
/// <param name="Power">The finite refraction power in engine units.</param>
public sealed record SetActorRefraction(Actor Actor, bool Enabled, float Power)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_refraction";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Enabled, Power };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        SpatialArguments.RequireFinite(Power, nameof(Power));
    }
}
