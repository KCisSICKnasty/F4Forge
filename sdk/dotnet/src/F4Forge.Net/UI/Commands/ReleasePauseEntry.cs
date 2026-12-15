using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Removes a pause menu entry.</summary>
internal sealed record ReleasePauseEntry(string Scope) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.pause.release";

    /// <inheritdoc />
    public object Arguments => new { Scope };
}
