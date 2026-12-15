using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads a localized description by plugin-local or runtime ID.</summary>
public sealed record GetFormDescription(string Plugin, uint LocalId) : IQuery<string>
{
    /// <inheritdoc />
    public string MethodName => "forms.description";

    /// <inheritdoc />
    public object Arguments => new { Plugin, LocalId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        FormAddress.Validate(messages, Plugin, LocalId, allowRuntimeId: true);
    }
}
