using F4Forge.Net.Operations;

namespace F4Forge.Net.Papyrus.Commands;

/// <summary>Stops observing a Papyrus result.</summary>
internal sealed record ForgetPapyrusCall(string Scope, string RequestId) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "papyrus.forget";

    /// <inheritdoc />
    public object Arguments => new { Scope, RequestId };
}
