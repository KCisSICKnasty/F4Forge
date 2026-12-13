using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormKeywordBatchesCaptureInputsAndValidateBeforeDispatch()
    {
        var item = new Form(_channel, new FormSnapshot(123, 7, "ALCH", "", "", false, false, false));
        var tag = new Form(_channel, item.Snapshot with { Type = "KYWD", FormId = 42 }).As<Keyword>();
        var stale = new Form(_channel, tag.Snapshot with { Session = 8 }).As<Keyword>();
        var input = new[] { tag };
        var request = new AddFormKeywords(item, input);
        input[0] = stale;
        using var add = _channel.Register<JsonElement, uint>("forms.add_keywords", arguments =>
        {
            Assert.Equal(42U, arguments.GetProperty("keywordIds")[0].GetUInt32());
            return 1;
        });
        Assert.Equal(1U, _channel.Execute(request));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new RemoveFormKeywords(item, [tag, stale])));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new ReplaceFormKeywords(item, [tag, tag])));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new AddFormKeywords(CreateActor(_channel), [tag])));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetDefaultKeyword(394)));
        Assert.Throws<ArgumentException>(() => _channel.Query(new KeywordByPlugin("../bad.esm", 1)));
        Assert.Throws<ArgumentException>(() => _channel.Query(new KeywordByEditorId("a\0b")));
    }
}
