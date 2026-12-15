namespace F4Forge.Net.Objects.Definitions;

/// <summary>Creates a keyword with an editor ID derived from its plugin and local ID.</summary>
public sealed record KeywordDefinition : FormDefinition<Keyword>
{
    internal override string Signature => "KYWD";
}
