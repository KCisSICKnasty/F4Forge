using F4Forge.Net.Operations;

namespace F4Forge.Net.Papyrus.Commands;

/// <summary>Revokes a Papyrus callback.</summary>
internal sealed record ReleasePapyrusFunction(string Key) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "papyrus.functions.release";

    /// <inheritdoc />
    public object Arguments => new { Key };
}
