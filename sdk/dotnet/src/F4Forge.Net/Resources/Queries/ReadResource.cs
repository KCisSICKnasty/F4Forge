using F4Forge.Net.Operations;

namespace F4Forge.Net.Resources.Queries;

/// <summary>Reads resource bytes or returns null if the resource is absent.</summary>
public sealed record ReadResource(string Path) : IQuery<int[]?>
{
    /// <inheritdoc />
    public string MethodName => "resources.read";

    /// <inheritdoc />
    public object Arguments => new { Path };
}
