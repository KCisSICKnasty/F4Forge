namespace F4Forge.Net.Objects;

/// <summary>A faction definition (FACT).</summary>
public sealed class Faction : Form, IFormType<Faction>
{
    private Faction(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected a faction definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type == "FACT";

    /// <inheritdoc />
    public new static Faction Create(Form form) => new(form);
}
