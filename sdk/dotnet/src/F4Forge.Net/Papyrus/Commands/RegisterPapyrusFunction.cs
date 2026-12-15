using F4Forge.Net.Operations;

namespace F4Forge.Net.Papyrus.Commands;

/// <summary>Binds a Papyrus function to an owned callback.</summary>
internal sealed record RegisterPapyrusFunction(
    string Script,
    string Name,
    string ReturnType,
    string[] Parameters,
    string Callback) : ICommand<string>
{
    /// <inheritdoc />
    public string MethodName => "papyrus.functions.register";

    /// <inheritdoc />
    public object Arguments => new { Script, Name, ReturnType, Parameters, Callback };
}
