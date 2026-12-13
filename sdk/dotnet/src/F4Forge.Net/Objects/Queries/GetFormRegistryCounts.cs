using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Counts both global registries under their respective read locks.</summary>
public sealed record GetFormRegistryCounts() : IQuery<FormRegistryCounts>
{
    /// <inheritdoc />
    public string MethodName => "forms.registry_counts";

    /// <inheritdoc />
    public object Arguments => new {  };
}
