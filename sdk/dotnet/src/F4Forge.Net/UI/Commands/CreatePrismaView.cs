using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Creates an owned view.</summary>
internal sealed record CreatePrismaView(string Scope, string Path) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "prisma.create";

    /// <inheritdoc />
    public object Arguments => new { Scope, Path };
}
