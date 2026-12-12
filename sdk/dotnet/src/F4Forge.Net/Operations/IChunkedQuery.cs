using F4Forge.Net.Messaging;

namespace F4Forge.Net.Operations;

// A logical query may need several bounded replies on the same scoped channel.
internal interface IChunkedQuery<TResult> : IQuery<TResult>
{
    TResult ReadAll(IMessageChannel messages);
}
