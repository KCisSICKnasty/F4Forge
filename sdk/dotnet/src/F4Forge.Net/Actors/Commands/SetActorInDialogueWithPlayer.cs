using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Updates the player dialogue flag for the current conversation partner.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="InDialogue">Whether to set the dialogue-with-player flag.</param>
public sealed record SetActorInDialogueWithPlayer(Actor Actor, bool InDialogue)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_in_dialogue_with_player";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, InDialogue };
}
