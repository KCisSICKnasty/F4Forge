using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Looks up a regular (0–253) or light (0–4095) load index.</summary>
public sealed record GetLoadedGameFile(ushort Index, bool Light = false) : IQuery<GameFile?>
{
    /// <inheritdoc />
    public string MethodName => "forms.loaded_file";

    /// <inheritdoc />
    public object Arguments => new { Index, Light };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Index, (ushort)(Light ? 4095 : 253));
    }
}
