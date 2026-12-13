using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests the end of an active NPC dialogue package.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record EndActorDialogue(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.end_dialogue";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
