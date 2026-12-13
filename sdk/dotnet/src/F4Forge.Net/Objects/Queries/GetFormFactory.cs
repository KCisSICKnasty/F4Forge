using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads factory metadata by numeric form type, or null for an unregistered slot.</summary>
public sealed record GetFormFactory(byte TypeId) : IQuery<FormFactoryInfo?>
{
    /// <inheritdoc />
    public string MethodName => "forms.factory";

    /// <inheritdoc />
    public object Arguments => new { TypeId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(TypeId, (byte)158);
    }
}
