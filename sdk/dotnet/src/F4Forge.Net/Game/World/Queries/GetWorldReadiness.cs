using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.World.Queries;

/// <summary>Reads cached readiness on any thread and verifies live conditions on the game thread.</summary>
public sealed record GetWorldReadiness : IQuery<WorldReadiness>
{
    /// <inheritdoc />
    public string MethodName => "game.world.get_readiness";

    /// <inheritdoc />
    public object? Arguments => null;
}
