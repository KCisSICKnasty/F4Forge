using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Saves.Queries;

/// <summary>Lists a plugin's keys in the current game's co-save data, sorted by UTF-8 bytes.</summary>
/// <param name="PluginId">The owning plugin's save ID.</param>
public sealed record ListSaveDataKeys(string PluginId) : IChunkedQuery<string[]>
{
    /// <inheritdoc />
    public string MethodName => "saves.list_keys";

    /// <inheritdoc />
    public object Arguments => new { PluginId, SaveDataChunks.Limit };

    string[] IChunkedQuery<string[]>.ReadAll(IMessageChannel messages)
    {
        return SaveDataChunks.ReadAll(messages, this, after => new { PluginId, SaveDataChunks.Limit, After = after });
    }

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        SaveDataLimits.ValidateSaveId(PluginId, nameof(PluginId));
    }
}
