using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormChangesCheckMaskWidthsAndFavorParticipants()
    {
        var actor = CreateActor(_channel);
        var expired = new Form(_channel, actor.Snapshot with { Session = 8 }).As<Reference>();
        using var flags = _channel.Register<JsonElement, ushort>("forms.set_in_game_flags",
            arguments => arguments.GetProperty("mask").GetUInt16());
        using var add = _channel.Register<JsonElement, bool>("forms.add_change",
            arguments => arguments.GetProperty("mask").GetUInt32() != uint.MaxValue);
        using var favor = _channel.Register<JsonElement, int>("forms.favor", arguments =>
        {
            Assert.Equal(actor.FormId, arguments.GetProperty("targetId").GetUInt32());
            return 3;
        });
        Assert.Equal(ushort.MaxValue, _channel.Execute(new SetFormInGameFlags(actor, ushort.MaxValue, true)));
        Assert.False(_channel.Execute(new AddFormChange(actor, uint.MaxValue)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new RemoveFormChange(actor, 0)));
        var request = new CalculateObjectFavor(actor, actor, actor, true, 1);
        Assert.Equal(3, _channel.Query(request));
        Assert.Throws<ArgumentException>(() => _channel.Query(request with { Target = expired }));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(request with { MoralityMultiplier = float.NaN }));
    }
}
