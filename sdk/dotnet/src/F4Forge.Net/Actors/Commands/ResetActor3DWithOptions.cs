using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a 3D rebuild with explicit flags and scheduling.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="ReloadAll">Whether to rebuild all actor 3D.</param>
/// <param name="AdditionalFlags">Additional update flags combined with bitwise OR.</param>
/// <param name="QueueReset">Queue through the engine. Immediate mode requires loaded 3D.</param>
/// <param name="ExcludeFlags">Update flags to exclude.</param>
public sealed record ResetActor3DWithOptions(
    Actor Actor,
    bool ReloadAll = false,
    Actor3DUpdateFlag AdditionalFlags = 0,
    bool QueueReset = true,
    Actor3DUpdateFlag ExcludeFlags = 0) : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.reset_3d_with_options";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        ReloadAll,
        AdditionalFlags,
        QueueReset,
        ExcludeFlags
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        const Actor3DUpdateFlag known = (Actor3DUpdateFlag)((1 << 12) - 1);
        if ((AdditionalFlags & ~known) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(AdditionalFlags));
        }
        if ((ExcludeFlags & ~known) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ExcludeFlags));
        }
    }
}
