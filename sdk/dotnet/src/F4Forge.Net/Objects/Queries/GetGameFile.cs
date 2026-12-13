using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Looks up a known file by filename, including inactive files.</summary>
public sealed record GetGameFile(string Plugin) : IQuery<GameFile?>
{
    /// <inheritdoc />
    public string MethodName => "forms.file";

    /// <inheritdoc />
    public object Arguments => new { Plugin };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Plugin);
        if (System.Text.Encoding.UTF8.GetByteCount(Plugin) > 260 || Plugin.IndexOfAny(['/', '\\', '\r', '\n', '\0', ':']) >= 0)
        {
            throw new ArgumentException("A game plugin filename is required.", nameof(Plugin));
        }
    }
}
