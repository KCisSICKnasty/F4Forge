namespace F4Forge.Net.Objects.Definitions;

/// <summary>Creates a miscellaneous inventory item. Omitted fields retain the source or factory defaults.</summary>
public sealed record MiscItemDefinition : FormDefinition<MiscItem>
{
    internal override string Signature => "MISC";

    internal override object Fields => new { Name, Model, Weight, Value };

    /// <summary>Display name.</summary>
    public string? Name { get; init; }

    /// <summary>Nonnegative weight of one item.</summary>
    public float? Weight { get; init; }

    /// <summary>Nonnegative item value.</summary>
    public int? Value { get; init; }

    /// <summary>Game model path.</summary>
    public string? Model { get; init; }

    internal override void Validate()
    {
        base.Validate();
        ValidateText(Name, nameof(Name), 4096);
        ValidateText(Model, nameof(Model), 1024);
        if (Weight is { } weight && (!float.IsFinite(weight) || weight < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(Weight));
        }
        if (Value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Value));
        }
    }
}
