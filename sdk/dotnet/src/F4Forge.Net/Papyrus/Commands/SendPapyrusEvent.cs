using F4Forge.Net.Operations;

namespace F4Forge.Net.Papyrus.Commands;

/// <summary>Dispatches an external event to its Papyrus receivers.</summary>
public sealed record SendPapyrusEvent(string Name, object?[] Parameters) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "papyrus.external.send";

    /// <inheritdoc />
    public object Arguments => new { Name, Arguments = Parameters };
}
