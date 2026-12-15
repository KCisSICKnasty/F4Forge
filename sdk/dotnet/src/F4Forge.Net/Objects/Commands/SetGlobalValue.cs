using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Updates a global on the game thread.</summary>
public sealed record SetGlobalValue(string Plugin, uint LocalId, float Value) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "forms.global.write";

    /// <inheritdoc />
    public object Arguments => new { Plugin, LocalId, Value };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        FormAddress.Validate(messages, Plugin, LocalId, allowRuntimeId: true);
        if (!float.IsFinite(Value))
        {
            throw new ArgumentOutOfRangeException(nameof(Value), "A global value must be finite.");
        }
    }
}
