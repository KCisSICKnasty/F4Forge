using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Time.Queries;

/// <summary>Reads the current global time multiplier.</summary>
public sealed record GetGlobalTimeMultiplier : IQuery<float>
{
    /// <inheritdoc />
    public string MethodName => "game.time.get_global_multiplier";

    /// <inheritdoc />
    public object? Arguments => null;
}
