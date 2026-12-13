namespace F4Forge.Net.Objects;

/// <summary>A combat style definition (CSTY).</summary>
public sealed class CombatStyle : Form, IFormType<CombatStyle>
{
    private CombatStyle(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected a combat style definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type == "CSTY";

    /// <inheritdoc />
    public new static CombatStyle Create(Form form) => new(form);
}
