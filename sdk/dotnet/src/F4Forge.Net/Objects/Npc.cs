namespace F4Forge.Net.Objects;

/// <summary>The NPC_ base definition shared by actor references.</summary>
public sealed class Npc : Form, IFormType<Npc>
{
    private Npc(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("The supplied form is not an NPC definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) => snapshot.Type == "NPC_" && !snapshot.IsReference;

    /// <inheritdoc />
    public new static Npc Create(Form form) => new(form);
}
