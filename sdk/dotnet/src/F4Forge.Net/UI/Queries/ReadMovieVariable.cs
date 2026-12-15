using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Reads a variable on an open Scaleform movie.</summary>
public sealed record ReadMovieVariable<T>(string Menu, string Path) : IQuery<T>
{
    /// <inheritdoc />
    public string MethodName => "ui.movie.read";

    /// <inheritdoc />
    public object Arguments => new { Menu, Path };
}
