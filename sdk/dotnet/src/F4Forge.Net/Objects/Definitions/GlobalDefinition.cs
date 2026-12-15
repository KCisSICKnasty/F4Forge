namespace F4Forge.Net.Objects.Definitions;

/// <summary>Creates a global variable.</summary>
public sealed record GlobalDefinition : FormDefinition<Global>
{
    internal override string Signature => "GLOB";

    internal override object Fields => new { Value };

    /// <summary>Finite initial value. Null retains the source or factory value.</summary>
    public float? Value { get; init; }

    internal override void Validate()
    {
        base.Validate();
        if (Value is { } value && !float.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(Value));
        }
    }
}
