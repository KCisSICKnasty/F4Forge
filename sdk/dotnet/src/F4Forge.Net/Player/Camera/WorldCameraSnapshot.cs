using F4Forge.Net.Objects;

namespace F4Forge.Net.Player.Camera;

/// <summary>World camera position, clipping distances and projection type.</summary>
public sealed record WorldCameraSnapshot(Position Position, float NearPlane, float FarPlane, bool Orthographic);
