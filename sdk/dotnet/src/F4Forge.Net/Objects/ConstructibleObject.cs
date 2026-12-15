namespace F4Forge.Net.Objects;

/// <summary>A crafting recipe registered with the engine.</summary>
public sealed class ConstructibleObject : Form, IFormType<ConstructibleObject>
{
    private ConstructibleObject(Form source) : base(source)
    {
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "COBJ";

    /// <inheritdoc />
    public new static ConstructibleObject Create(Form form)
    {
        ArgumentNullException.ThrowIfNull(form);
        if (!Matches(form.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not a COBJ record.");
        }
        return new ConstructibleObject(form);
    }
}
