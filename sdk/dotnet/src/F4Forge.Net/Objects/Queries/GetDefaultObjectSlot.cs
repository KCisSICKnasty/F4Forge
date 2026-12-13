using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads metadata independently of slot initialization.</summary>
public sealed record GetDefaultObjectSlot(ushort Index) : IQuery<DefaultObjectSlot>
{
    /// <inheritdoc />
    public string MethodName => "forms.default_slot";

    /// <inheritdoc />
    public object Arguments => new { Index };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Index, (ushort)393);
    }
}
