namespace F4Forge.Net.Objects;

/// <summary>An ammunition definition (AMMO).</summary>
public sealed class Ammo : Form, IFormType<Ammo>
{
    private Ammo(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected an ammunition definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type == "AMMO";

    /// <inheritdoc />
    public new static Ammo Create(Form form) => new(form);
}
