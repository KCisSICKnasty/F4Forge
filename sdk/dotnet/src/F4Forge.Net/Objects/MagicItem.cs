namespace F4Forge.Net.Objects;

/// <summary>A magic item definition (SPEL, SCRL, ALCH, INGR, ENCH).</summary>
public sealed class MagicItem : Form, IFormType<MagicItem>
{
    private MagicItem(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected a magic item definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type is "SPEL" or "SCRL" or "ALCH" or "INGR" or "ENCH";

    /// <inheritdoc />
    public new static MagicItem Create(Form form) => new(form);
}
