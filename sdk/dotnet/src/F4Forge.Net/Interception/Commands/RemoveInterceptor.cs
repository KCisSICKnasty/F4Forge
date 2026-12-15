using F4Forge.Net.Operations;

namespace F4Forge.Net.Interception.Commands;

/// <summary>Revokes an interceptor callback.</summary>
internal sealed record RemoveInterceptor(ulong Registration) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "interceptors.remove";

    /// <inheritdoc />
    public object Arguments => new { Registration };
}
