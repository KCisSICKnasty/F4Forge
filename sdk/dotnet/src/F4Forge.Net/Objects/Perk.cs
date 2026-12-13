namespace F4Forge.Net.Objects;

/// <summary>A perk definition (PERK).</summary>
public sealed class Perk : Form, IFormType<Perk>
{
    private Perk(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected a perk definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type is "PERK";

    /// <inheritdoc />
    public new static Perk Create(Form form) => new(form);
}
