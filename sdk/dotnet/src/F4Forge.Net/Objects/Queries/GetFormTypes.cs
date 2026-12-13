using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Lists all named signatures in the game form type table.</summary>
public sealed record GetFormTypes() : IQuery<IReadOnlyList<FormTypeInfo>>
{
    /// <inheritdoc />
    public string MethodName => "forms.types";

    /// <inheritdoc />
    public object Arguments => new { };
}
