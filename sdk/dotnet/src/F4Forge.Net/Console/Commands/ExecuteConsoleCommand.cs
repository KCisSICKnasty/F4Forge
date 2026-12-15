using F4Forge.Net.Operations;

namespace F4Forge.Net.Console.Commands;

/// <summary>Submits a console command on the game thread.</summary>
public sealed record ExecuteConsoleCommand(string Command) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "console.execute";

    /// <inheritdoc />
    public object Arguments => new { Command };
}
