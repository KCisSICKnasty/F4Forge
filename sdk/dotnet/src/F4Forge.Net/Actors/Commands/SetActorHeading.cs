using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Sets the heading in the same engine units returned by GetActorHeading.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Heading">The finite heading value.</param>
public sealed record SetActorHeading(Actor Actor, float Heading)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_heading";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Heading };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        SpatialArguments.RequireFinite(Heading, nameof(Heading));
    }
}
