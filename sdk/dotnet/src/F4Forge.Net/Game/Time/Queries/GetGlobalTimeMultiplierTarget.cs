using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Time.Queries;

/// <summary>Reads the target global time multiplier.</summary>
public sealed record GetGlobalTimeMultiplierTarget : IQuery<float>
{
    /// <inheritdoc />
    public string MethodName => "game.time.get_global_multiplier_target";

    /// <inheritdoc />
    public object? Arguments => null;
}
