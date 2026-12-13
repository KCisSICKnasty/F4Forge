using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks one named 3D update flag.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="Flag">The individual flag to check.</param>
public sealed record GetActor3DUpdateFlag(Actor Actor, Actor3DUpdateFlag Flag)
    : ActorOperation(Actor), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_3d_update_flag";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Flag };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!Enum.IsDefined(Flag))
        {
            throw new ArgumentOutOfRangeException(nameof(Flag));
        }
    }
}
