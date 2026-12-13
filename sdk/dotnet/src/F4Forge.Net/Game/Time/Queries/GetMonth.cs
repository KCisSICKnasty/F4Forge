using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Time.Queries;

/// <summary>Reads the calendar month with January at zero.</summary>
public sealed record GetMonth : IQuery<uint>
{
    /// <inheritdoc />
    public string MethodName => "game.time.get_month";

    /// <inheritdoc />
    public object? Arguments => null;
}
