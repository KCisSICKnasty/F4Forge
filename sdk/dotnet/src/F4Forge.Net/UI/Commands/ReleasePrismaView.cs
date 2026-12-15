using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Retires an owned view.</summary>
internal sealed record ReleasePrismaView(string Scope) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "prisma.release";

    /// <inheritdoc />
    public object Arguments => new { Scope };
}
