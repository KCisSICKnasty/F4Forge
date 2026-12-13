using F4Forge.Net.Messaging;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Resolves a default manager slot or returns null for an uninitialized slot.</summary>
public sealed record GetDefaultObject<TForm>(ushort Index) : IFormQuery<TForm>
    where TForm : Form, IFormType<TForm>
{
    /// <inheritdoc />
    public string MethodName => "forms.default_object";

    /// <inheritdoc />
    public object Arguments => new { Index };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Index, (ushort)393);
    }
}
