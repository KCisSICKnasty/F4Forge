using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Writes a variable on an open Scaleform movie.</summary>
public sealed record WriteMovieVariable(string Menu, string Path, object? Value) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.movie.write";

    /// <inheritdoc />
    public object Arguments => new { Menu, Path, Value };
}
