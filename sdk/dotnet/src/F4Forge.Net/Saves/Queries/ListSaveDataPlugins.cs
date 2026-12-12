using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Saves.Queries;

/// <summary>Lists the save IDs that have data in the current game, including plugins that
/// are not installed. Compare it with the installed plugins to find orphaned data.</summary>
public sealed record ListSaveDataPlugins : IChunkedQuery<string[]>
{
    /// <inheritdoc />
    public string MethodName => "saves.list_plugins";

    /// <inheritdoc />
    public object Arguments => new { SaveDataChunks.Limit };

    string[] IChunkedQuery<string[]>.ReadAll(IMessageChannel messages)
    {
        return SaveDataChunks.ReadAll(messages, this, after => new { SaveDataChunks.Limit, After = after });
    }

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
    }
}
