using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Checks whether a regular or light plugin is loaded.</summary>
public sealed record IsGamePluginActive(string Name) : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "forms.plugin_active";

    /// <inheritdoc />
    public object Arguments => new { Name };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        new GetGameFile(Name).Validate(messages);
    }
}
