using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Changes the speech flag during dialogue and returns its effective value.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Done">The requested speech completion flag.</param>
public sealed record SetActorSpeakingDone(Actor Actor, bool Done)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.set_speaking_done";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Done };
}
