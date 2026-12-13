namespace F4Forge.Net.Objects;

/// <summary>A cell definition (CELL).</summary>
public sealed class Cell : Form, IFormType<Cell>
{
    private Cell(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected a cell definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type == "CELL";

    /// <inheritdoc />
    public new static Cell Create(Form form) => new(form);
}
