using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Commands;

/// <summary>Queues the engine's first-person visibility request.</summary>
/// <param name="Show">Whether to show first person.</param>
public sealed record ShowFirstPerson(bool Show) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.show_first_person";

    /// <inheritdoc />
    public object Arguments => new { Show };
}
