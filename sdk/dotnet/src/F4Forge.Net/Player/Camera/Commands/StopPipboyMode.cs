using F4Forge.Net.Operations;

namespace F4Forge.Net.Player.Camera.Commands;

/// <summary>Stops Pip-Boy camera mode.</summary>
public sealed record StopPipboyMode : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "player.camera.stop_pipboy";

    /// <inheritdoc />
    public object? Arguments => null;
}
