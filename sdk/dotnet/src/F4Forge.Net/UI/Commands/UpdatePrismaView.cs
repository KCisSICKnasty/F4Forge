using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Updates an owned view.</summary>
internal sealed record UpdatePrismaView(string Scope, string Operation, string? Message) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "prisma.update";

    /// <inheritdoc />
    public object Arguments => new { Scope, Operation, Message };
}
