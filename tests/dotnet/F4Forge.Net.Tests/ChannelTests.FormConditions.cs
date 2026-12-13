using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormConditionsValidateAllParticipantsAndPreserveIndexZero()
    {
        var actor = CreateActor(_channel);
        var target = CreateActor(_channel, 33);
        var expired = new Form(_channel, target.Snapshot with { Session = 1 }).As<Reference>();
        var recipe = new Form(_channel, new FormSnapshot(55, 7, "COBJ", "", "", false, false, false));
        using var read = _channel.Register<JsonElement, FormCondition[]>("forms.conditions",
            _ => [new FormCondition(42, 1.5f, 2, true)]);
        using var check = _channel.Register<JsonElement, bool>("forms.check_conditions", arguments =>
        {
            Assert.Equal(actor.FormId, arguments.GetProperty("subjectId").GetUInt32());
            Assert.Equal(target.FormId, arguments.GetProperty("targetId").GetUInt32());
            return arguments.GetProperty("itemIndex").GetUInt16() == 0;
        });
        var request = new CheckFormConditions(recipe, actor, target, ItemIndex: 0);
        Assert.Equal(1.5f, Assert.Single(_channel.Query(new GetFormConditions(recipe))).ComparisonValue);
        Assert.True(_channel.Query(request));
        Assert.Throws<ArgumentException>(() => _channel.Query(request with { Subject = expired }));
        Assert.Throws<ArgumentException>(() => _channel.Query(request with { Target = expired }));
        Assert.Throws<ArgumentException>(() => _channel.Query(request with { ExcludeFunction = 42 }));
    }
}
