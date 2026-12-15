using F4Forge.Net.Messaging;
using F4Forge.Net.Objects.Queries;

namespace F4Forge.Net.Objects;

internal static class FormAddress
{
    internal static void Validate(IMessageChannel messages, string plugin, uint localId, bool allowRuntimeId)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        if (allowRuntimeId && plugin.Length == 0)
        {
            ArgumentOutOfRangeException.ThrowIfZero(localId);
            return;
        }

        new GetGameFile(plugin).Validate(messages);
        // Only the native file record can tell whether an ESP uses a light index.
        ArgumentOutOfRangeException.ThrowIfGreaterThan(localId, 0xFFFFFFu);
    }
}
