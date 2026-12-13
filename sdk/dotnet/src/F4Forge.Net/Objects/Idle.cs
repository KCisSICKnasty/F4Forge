namespace F4Forge.Net.Objects;

/// <summary>An idle animation definition (IDLE).</summary>
public sealed class Idle : Form, IFormType<Idle>
{
    private Idle(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected an idle animation definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type is "IDLE";

    /// <inheritdoc />
    public new static Idle Create(Form form) => new(form);
}
