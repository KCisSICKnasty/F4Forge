namespace F4Forge.Net.Objects;

/// <summary>A scoped GLOB form.</summary>
public sealed class Global : Form, IFormType<Global>
{
    private Global(Form source) : base(source)
    {
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "GLOB";

    /// <inheritdoc />
    public new static Global Create(Form form)
    {
        ArgumentNullException.ThrowIfNull(form);
        if (!Matches(form.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not a GLOB record.");
        }
        return new Global(form);
    }
}
