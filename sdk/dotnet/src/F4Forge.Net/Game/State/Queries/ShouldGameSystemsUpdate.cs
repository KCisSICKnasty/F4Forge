using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.State.Queries;

/// <summary>Reports whether game systems should update.</summary>
public sealed record ShouldGameSystemsUpdate : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.state.should_systems_update";

    /// <inheritdoc />
    public object? Arguments => null;
}
