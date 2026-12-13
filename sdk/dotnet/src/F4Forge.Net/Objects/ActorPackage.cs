namespace F4Forge.Net.Objects;

/// <summary>An AI package definition (PACK).</summary>
public sealed class ActorPackage : Form, IFormType<ActorPackage>
{
    private ActorPackage(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected an AI package definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type == "PACK";

    /// <inheritdoc />
    public new static ActorPackage Create(Form form) => new(form);
}
