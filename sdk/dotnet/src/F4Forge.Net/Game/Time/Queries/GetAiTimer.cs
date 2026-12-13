using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Time.Queries;

/// <summary>Reads the engine AI timer.</summary>
public sealed record GetAiTimer : IQuery<float>
{
    /// <inheritdoc />
    public string MethodName => "game.time.get_ai_timer";

    /// <inheritdoc />
    public object? Arguments => null;
}
