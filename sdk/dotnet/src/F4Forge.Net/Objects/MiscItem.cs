namespace F4Forge.Net.Objects;

/// <summary>A scoped MISC form.</summary>
public sealed class MiscItem : Form, IFormType<MiscItem>
{
    private MiscItem(Form source) : base(source)
    {
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "MISC";

    /// <inheritdoc />
    public new static MiscItem Create(Form form)
    {
        ArgumentNullException.ThrowIfNull(form);
        if (!Matches(form.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not a MISC record.");
        }
        return new MiscItem(form);
    }
}
