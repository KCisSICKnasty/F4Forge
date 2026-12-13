using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormDefaultsValidateSlotsAndWrapTypedResults()
    {
        var player = CreateActor(_channel);
        var objects = new GameObjects(_channel);
        using var lookup = _channel.Register<JsonElement, FormSnapshot?>("forms.default_object",
            arguments => arguments.GetProperty("index").GetInt32() == 393 ? player.Snapshot : null);
        Assert.Null(objects.Query(new GetDefaultObject<Form>(0)));
        Assert.Equal(player.FormId, objects.Query(new GetDefaultObject<Actor>(393))!.FormId);
        Assert.Throws<InvalidCastException>(() => objects.Query(new GetDefaultObject<Keyword>(393)));
        Assert.Throws<ArgumentOutOfRangeException>(() => objects.Query(new GetDefaultObject<Form>(394)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetDefaultObjectSlot(394)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetFormFactory(159)));
    }
}
