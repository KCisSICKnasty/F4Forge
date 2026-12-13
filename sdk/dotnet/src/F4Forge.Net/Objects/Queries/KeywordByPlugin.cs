using F4Forge.Net.Messaging;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Looks up a KYWD record by its plugin-local ID.</summary>
public sealed record KeywordByPlugin(string Plugin, uint LocalId) : IFormQuery<Keyword>
{
    /// <inheritdoc />
    public string MethodName => "forms.keyword_by_plugin";

    /// <inheritdoc />
    public object Arguments => new { Plugin, LocalId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        new GetGameFile(Plugin).Validate(messages);
        ArgumentOutOfRangeException.ThrowIfZero(LocalId);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(LocalId, 0xffffffU);
    }
}
