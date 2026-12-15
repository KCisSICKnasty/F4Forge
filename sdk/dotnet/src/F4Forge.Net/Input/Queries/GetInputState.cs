using F4Forge.Net.Operations;

namespace F4Forge.Net.Input.Queries;

/// <summary>Reads the current pause state and keyboard modifiers.</summary>
public sealed record GetInputState() : IQuery<InputSnapshot>
{
    /// <inheritdoc />
    public string MethodName => "input.state";

    /// <inheritdoc />
    public object? Arguments => null;
}
