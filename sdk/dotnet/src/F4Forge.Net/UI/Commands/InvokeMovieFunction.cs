using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Invokes a Scaleform function and copies the result.</summary>
public sealed record InvokeMovieFunction<T>(string Menu, string Path, object?[] Parameters) : ICommand<T>
{
    /// <inheritdoc />
    public string MethodName => "ui.movie.invoke";

    /// <inheritdoc />
    public object Arguments => new { Menu, Path, Arguments = Parameters };
}
