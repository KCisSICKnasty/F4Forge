using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.State.Queries;

/// <summary>Reads the latest F4SE data-ready notification from any thread.</summary>
public sealed record IsGameDataReady : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "runtime.data_ready";

    /// <inheritdoc />
    public object? Arguments => null;
}
