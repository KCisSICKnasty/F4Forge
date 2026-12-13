using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests one-shot playback by editor name and copies the immediate sound status.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="EditorName">Sound editor name without embedded nulls.</param>
/// <param name="UsageFlags">Engine sound usage flags.</param>
public sealed record PlayActorSound(Actor Actor, string EditorName, uint UsageFlags = 0)
    : ActorOperation(Actor), ICommand<ActorSoundStatus>
{
    /// <inheritdoc />
    public override string MethodName => "actors.play_sound";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        EditorName,
        UsageFlags
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentException.ThrowIfNullOrWhiteSpace(EditorName);
        if (EditorName.Contains('\0'))
        {
            throw new ArgumentException("Sound editor names cannot contain null characters.", nameof(EditorName));
        }
    }
}
