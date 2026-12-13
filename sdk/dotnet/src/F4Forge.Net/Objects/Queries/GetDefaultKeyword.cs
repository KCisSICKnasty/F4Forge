using F4Forge.Net.Messaging;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Resolves a manager slot only if the object is a keyword.</summary>
public sealed record GetDefaultKeyword(ushort Index) : IFormQuery<Keyword>
{
    /// <inheritdoc />
    public string MethodName => "forms.default_keyword";

    /// <inheritdoc />
    public object Arguments => new { Index };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Index, (ushort)393);
    }
}
