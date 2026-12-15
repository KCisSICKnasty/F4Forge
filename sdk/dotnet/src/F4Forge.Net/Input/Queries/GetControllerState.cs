using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Input.Queries;

/// <summary>Reads an XInput controller by index.</summary>
public sealed record GetControllerState(int Index) : IQuery<ControllerSnapshot>
{
    /// <inheritdoc />
    public string MethodName => "input.controller";

    /// <inheritdoc />
    public object Arguments => new { Index };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(Index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Index, 3);
    }
}
