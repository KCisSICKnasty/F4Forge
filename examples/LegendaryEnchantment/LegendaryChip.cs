using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Definitions;

namespace LegendaryEnchantment;

internal static class LegendaryChip
{
    internal static MiscItemDefinition Definition { get; } = new()
    {
        Id = "LegendaryChip",
        Name = "Legendary Chip",
        Model = @"Props\LibraryToken01.nif",
        Weight = 0,
        Value = 0,
        Lifetime = FormLifetime.Persistent
    };
}
