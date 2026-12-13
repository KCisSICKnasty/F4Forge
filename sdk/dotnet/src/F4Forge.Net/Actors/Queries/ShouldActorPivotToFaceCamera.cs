using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Checks whether the actor should pivot to face the camera.</summary>
/// <param name="Actor">The actor to query.</param>
public sealed record ShouldActorPivotToFaceCamera(Actor Actor) : ActorQuery<bool>(Actor)
{
    /// <inheritdoc />
    public override string MethodName => "actors.should_pivot_to_face_camera";
}
