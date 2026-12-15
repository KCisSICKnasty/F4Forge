using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads a global by plugin-local ID or by runtime ID when Plugin is empty.</summary>
public sealed record GetGlobalValue(string Plugin, uint LocalId) : IQuery<float>
{
    /// <inheritdoc />
    public string MethodName => "forms.global.read";

    /// <inheritdoc />
    public object Arguments => new { Plugin, LocalId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        FormAddress.Validate(messages, Plugin, LocalId, allowRuntimeId: true);
    }
}
