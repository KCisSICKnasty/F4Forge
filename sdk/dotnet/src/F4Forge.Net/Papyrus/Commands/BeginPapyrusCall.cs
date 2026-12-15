using F4Forge.Net.Operations;

namespace F4Forge.Net.Papyrus.Commands;

/// <summary>Begins a scoped async VM operation.</summary>
internal sealed record BeginPapyrusCall(
    string Scope,
    string RequestId,
    string Operation,
    string ScriptName,
    string Name,
    PapyrusObject? Target,
    PapyrusValue[] Parameters) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "papyrus.begin";

    /// <inheritdoc />
    public object Arguments => new { Scope, RequestId, Operation, ScriptName, Name, Target, Arguments = Parameters };
}
