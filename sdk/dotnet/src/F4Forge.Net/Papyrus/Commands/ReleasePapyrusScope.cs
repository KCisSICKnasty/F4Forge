using F4Forge.Net.Operations;

namespace F4Forge.Net.Papyrus.Commands;

/// <summary>Releases a Papyrus scope.</summary>
internal sealed record ReleasePapyrusScope(string Scope) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "papyrus.release";

    /// <inheritdoc />
    public object Arguments => new { Scope };
}
