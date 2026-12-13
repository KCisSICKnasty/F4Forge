using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Looks up known and loaded file indices by plugin filename.</summary>
public sealed record GetGameFileIndices(string Plugin) : IQuery<GameFileIndices>
{
    /// <inheritdoc />
    public string MethodName => "forms.file_indices";

    /// <inheritdoc />
    public object Arguments => new { Plugin };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        new GetGameFile(Plugin).Validate(messages);
    }
}
