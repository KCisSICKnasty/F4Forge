using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Checks the current game data handler for a runtime form ID.</summary>
public sealed record IsFormIdInUse(uint FormId) : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "forms.id_in_use";

    /// <inheritdoc />
    public object Arguments => new { FormId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfZero(FormId);
    }
}
