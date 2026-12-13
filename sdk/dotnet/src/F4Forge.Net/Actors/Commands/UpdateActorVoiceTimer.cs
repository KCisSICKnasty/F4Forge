using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Updates an active voice timer and returns the resulting engine value.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Force">Pass the engine's forced-update flag during an active line.</param>
public sealed record UpdateActorVoiceTimer(Actor Actor, bool Force)
    : ActorOperation(Actor), ICommand<float>
{
    /// <inheritdoc />
    public override string MethodName => "actors.update_voice_timer";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, Force };
}
