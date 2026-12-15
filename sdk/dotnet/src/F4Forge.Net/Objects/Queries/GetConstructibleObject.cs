using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the output, workbench and ingredients of a COBJ record.</summary>
public sealed record GetConstructibleObject(ConstructibleObject Recipe)
    : FormOperation(Recipe), IQuery<ConstructibleObjectSnapshot>
{
    /// <inheritdoc />
    public override string MethodName => "forms.constructible_object";

    /// <inheritdoc />
    public override object Arguments => new { Recipe.FormId, Recipe.Session };
}
