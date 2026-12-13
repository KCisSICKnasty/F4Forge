namespace F4Forge.Net.Objects;

/// <summary>An actor action definition (AACT).</summary>
public sealed class ActorAction : Form, IFormType<ActorAction>
{
    private ActorAction(Form source) : base(source)
    {
        if (!Matches(source.Snapshot))
        {
            throw new InvalidCastException("Expected an actor action definition.");
        }
    }

    /// <inheritdoc />
    public new static bool Matches(FormSnapshot snapshot) =>
        !snapshot.IsReference && snapshot.Type == "AACT";

    /// <inheritdoc />
    public new static ActorAction Create(Form form) => new(form);
}
