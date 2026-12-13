using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Time.Queries;

/// <summary>Reads elapsed calendar time in game hours.</summary>
public sealed record GetHoursPassed : IQuery<float>
{
    /// <inheritdoc />
    public string MethodName => "game.time.get_hours_passed";

    /// <inheritdoc />
    public object? Arguments => null;
}
