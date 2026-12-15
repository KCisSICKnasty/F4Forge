using F4Forge.Net.Operations;

namespace F4Forge.Net.Interception.Commands;

/// <summary>Registers an owned interceptor callback.</summary>
internal sealed record RegisterInterceptor(string Name, string Method) : ICommand<ulong>
{
    /// <inheritdoc />
    public string MethodName => "interceptors.register";

    /// <inheritdoc />
    public object Arguments => new { Name, Method };
}
