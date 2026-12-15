using F4Forge.Net.Operations;

namespace F4Forge.Net.Diagnostics.Commands;

internal sealed record RecordDiagnostic(DiagnosticRecord Entry) : ICommand<bool>
{
    public string MethodName => "diagnostics.record";
    public object Arguments => Entry;
}
