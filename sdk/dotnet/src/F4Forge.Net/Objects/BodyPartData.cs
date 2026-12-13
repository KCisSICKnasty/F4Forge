namespace F4Forge.Net.Objects;

/// <summary>A body part definition (BPTD) used by the engine.</summary>
public sealed class BodyPartData : Form, IFormType<BodyPartData>
{
    private BodyPartData(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not a body part definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "BPTD" && !snapshot.IsReference;

    /// <inheritdoc />
    public new static BodyPartData Create(Form form) => new(form);
}
