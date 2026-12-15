using F4Forge.Net.Operations;

namespace F4Forge.Net.Console.Queries;

/// <summary>Checks whether a console alias can be registered.</summary>
internal sealed record ValidateConsoleAlias(string Alias) : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "console.validate_alias";

    /// <inheritdoc />
    public object Arguments => new { Alias };
}
