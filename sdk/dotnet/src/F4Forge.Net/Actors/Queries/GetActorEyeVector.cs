using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Reads the origin and direction of the actor's gaze.</summary>
/// <param name="Actor">The target actor.</param>
/// <param name="IncludeCameraOffset">Whether to account for the camera offset.</param>
public sealed record GetActorEyeVector(Actor Actor, bool IncludeCameraOffset = false)
    : ActorOperation(Actor), IQuery<ActorEyeVector>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_eye_vector";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session, IncludeCameraOffset };
}
