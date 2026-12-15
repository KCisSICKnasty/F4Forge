using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Registers an owned pause menu entry.</summary>
internal sealed record RegisterPauseEntry(string Scope, string Label) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.pause.register";

    /// <inheritdoc />
    public object Arguments => new { Scope, Label };
}
