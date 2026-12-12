using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Saves;

internal static class SaveDataChunks
{
    // Even 256 fully escaped 256-byte keys fit in a single transport message.
    internal const int Limit = 256;

    internal static string[] ReadAll(IMessageChannel messages, IQuery<string[]> query, Func<string, object> nextChunk)
    {
        var chunk = messages.Call<string[]>(query.MethodName, query.Arguments);
        if (chunk.Length < Limit)
        {
            return chunk;
        }

        var values = new List<string>(chunk);
        while (chunk.Length == Limit)
        {
            // The cursor is the last native key. UTF-16 ordering can differ from UTF-8.
            var after = chunk[^1];
            chunk = messages.Call<string[]>(query.MethodName, nextChunk(after));
            if (chunk.Length > 0 && chunk[^1] == after)
            {
                throw new InvalidDataException("The save data cursor did not advance.");
            }
            values.AddRange(chunk);
        }
        return values.ToArray();
    }
}
