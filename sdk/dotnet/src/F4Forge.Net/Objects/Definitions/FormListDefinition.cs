namespace F4Forge.Net.Objects.Definitions;

/// <summary>Creates an empty form list or copies the entries of a source list.</summary>
public sealed record FormListDefinition : FormDefinition<FormList>
{
    internal override string Signature => "FLST";
}
