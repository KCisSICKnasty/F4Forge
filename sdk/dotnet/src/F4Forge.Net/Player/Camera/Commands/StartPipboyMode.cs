using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Starts Pip-Boy camera mode.</summary>
/// <param name="Force">Whether to force the Pip-Boy mode camera.</param>
public sealed record StartPipboyMode(bool Force) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.start_pipboy";

    /// <inheritdoc />
    public object Arguments => new { Force };
}
