using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormRegistryPreservesSignedComparisonsAndMissingTables()
    {
        var actor = CreateActor(_channel);
        using var counts = _channel.Register<JsonElement, FormRegistryCounts>("forms.registry_counts",
            _ => new FormRegistryCounts(20, null, 3, 0));
        using var compare = _channel.Register<JsonElement, int>("forms.compare",
            arguments => arguments.GetProperty("otherId").GetUInt32() == 33 ? -1 : 1);
        using var check = _channel.Register<JsonElement, bool>("forms.matches_types", arguments =>
            arguments.GetProperty("exclude").GetBoolean() && arguments.GetProperty("second").GetByte() == 0);
        Assert.Null(_channel.Query(new GetFormRegistryCounts()).ByEditorId);
        Assert.Equal(-1, _channel.Query(new CompareForms(actor, CreateActor(_channel, 33))));
        Assert.True(_channel.Query(new MatchesFormTypes(actor, 158, 0, true)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new MatchesFormTypes(actor, 0, 159)));
    }
}
