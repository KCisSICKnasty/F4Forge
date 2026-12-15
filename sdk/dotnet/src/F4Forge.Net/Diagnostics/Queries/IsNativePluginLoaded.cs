using F4Forge.Net.Operations;

namespace F4Forge.Net.Diagnostics.Queries;

/// <summary>Checks a native module filename in the current process.</summary>
public sealed record IsNativePluginLoaded(string Name) : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "runtime.native_plugin_loaded";

    /// <inheritdoc />
    public object Arguments => new { Name };
}
