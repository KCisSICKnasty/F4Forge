using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormKeywordsPreserveSlotZeroAndRejectReplacedIdentities()
    {
        var actor = CreateActor(_channel);
        var keyword = new Form(_channel, new FormSnapshot(42, 7, "KYWD", "", "", false, false, false)).As<Keyword>();
        var list = new Form(_channel, new FormSnapshot(99, 7, "FLST", "", "", false, false, false)).As<FormList>();
        using var lookup = _channel.Register<JsonElement, uint?>("forms.keyword_index", arguments =>
        {
            Assert.Equal(keyword.FormId, arguments.GetProperty("otherId").GetUInt32());
            Assert.Equal(actor.Session, arguments.GetProperty("otherSession").GetUInt64());
            return 0;
        });
        using var entry = _channel.Register<JsonElement, uint?>("forms.list_index", _ => null);
        using var edit = _channel.Register<JsonElement, bool>("forms.set_keyword",
            arguments => arguments.GetProperty("present").GetBoolean());
        Assert.Equal(0U, _channel.Query(new GetKeywordIndex(actor, keyword)));
        Assert.Null(_channel.Query(new GetFormListIndex(list, actor)));
        Assert.True(_channel.Execute(new SetFormKeyword(actor, keyword, true)));
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetKeywordIndex(actor, keyword) with { Related = actor }));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new AddFormListEntry(list, actor) with { Form = actor }));
        Assert.Throws<ArgumentException>(() => _channel.Query(new HasKeywordText(actor, "")));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetTypedKeywordIndex(keyword, 19)));
    }
}
