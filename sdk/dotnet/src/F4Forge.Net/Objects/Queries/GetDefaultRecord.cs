using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Queries;

/// <summary>Reads the indexed DFOB registry entry, independent of the default manager slot table.</summary>
public sealed record GetDefaultRecord(uint Index) : IQuery<FormSnapshot?>
{
    /// <inheritdoc />
    public string MethodName => "forms.default_record";

    /// <inheritdoc />
    public object Arguments => new { Index };
}
