using F4Forge.Net.Objects;

namespace F4Forge.Net.Actors;

internal static class SpatialArguments
{
    public static void RequireFinite(float value, string name)
    {
        if (!float.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(name, "The value must be finite.");
        }
    }

    public static void RequireFinite(Position point, string name)
    {
        RequireFinite(point.X, name);
        RequireFinite(point.Y, name);
        RequireFinite(point.Z, name);
    }
}
