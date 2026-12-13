using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Runs the engine mod check with its ever-modded option.</summary>
public sealed record CheckModsLoaded(bool EverModded) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "forms.check_mods_loaded";

    /// <inheritdoc />
    public object Arguments => new { EverModded };
}
