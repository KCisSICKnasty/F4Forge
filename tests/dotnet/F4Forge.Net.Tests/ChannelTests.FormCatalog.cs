using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormCatalogPreservesAbsentIndicesAndValidatesSearchTerms()
    {
        var actor = CreateActor(_channel);
        using var indices = _channel.Register<JsonElement, GameFileIndices>("forms.file_indices",
            _ => new GameFileIndices(254, null, 0));
        using var types = _channel.Register<JsonElement, FormTypeInfo[]>("forms.types",
            _ => [new FormTypeInfo(1, "TES4", 42)]);
        using var text = _channel.Register<JsonElement, string?>("forms.subtag_text", _ => null);
        var result = _channel.Query(new GetGameFileIndices("Example.esl"));
        Assert.Null(result.LoadedIndex);
        Assert.Equal((ushort)0, result.LightIndex);
        Assert.Equal("TES4", Assert.Single(_channel.Query(new GetFormTypes())).Signature);
        Assert.Null(_channel.Query(new GetFormSubTagText(actor, "Unknown")));
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetFormSubTagText(actor, "a\0b")));
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetGameFileIndices("a/b")));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new IsChildFormType(actor, 159)));
    }
}
