namespace F4Forge.Net.Player.Camera;

/// <summary>A populated camera slot and whether it is active at the time of the query.</summary>
public sealed record CameraStateSnapshot(CameraState State, bool Active);
