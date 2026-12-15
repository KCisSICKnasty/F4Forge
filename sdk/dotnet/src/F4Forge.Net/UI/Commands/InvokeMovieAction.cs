using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Invokes a Scaleform function and discards the result.</summary>
public sealed record InvokeMovieAction(string Menu, string Path, object?[] Parameters) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.movie.invoke";

    /// <inheritdoc />
    public object Arguments => new { Menu, Path, Arguments = Parameters, DiscardResult = true };
}
