namespace F4Forge.Net.Player.Camera;

/// <summary>Camera orientation with scalar component W and vector components X, Y and Z.</summary>
public readonly record struct CameraRotation(float W, float X, float Y, float Z);
