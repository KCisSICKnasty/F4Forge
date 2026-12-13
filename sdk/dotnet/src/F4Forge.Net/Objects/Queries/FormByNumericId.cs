using F4Forge.Net.Messaging;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Finds a form using its engine numeric ID.</summary>
public sealed record FormByNumericId<TForm>(uint NumericId) : IFormQuery<TForm>
    where TForm : Form, IFormType<TForm>
{
    /// <inheritdoc />
    public string MethodName => "forms.by_numeric_id";

    /// <inheritdoc />
    public object Arguments => new { NumericId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfZero(NumericId);
    }
}
