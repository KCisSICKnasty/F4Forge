using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Checks for the Prisma renderer on the game thread.</summary>
public sealed record IsPrismaAvailable() : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "prisma.available";

    /// <inheritdoc />
    public object? Arguments => null;
}
