using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads a recipe, perk or magic effect condition list in engine order.</summary>
public sealed record GetFormConditions(Form Form) : FormOperation(Form), IQuery<IReadOnlyList<FormCondition>>
{
    /// <inheritdoc />
    public override string MethodName => "forms.conditions";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
