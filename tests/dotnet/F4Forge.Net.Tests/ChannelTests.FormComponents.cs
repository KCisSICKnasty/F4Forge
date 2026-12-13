using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormComponentsPreserveNumericIdentityAndActorOptIn()
    {
        var actor = CreateActor(_channel);
        var owner = CreateActor(_channel, 33);
        var id = new FormNumericId(0xff000801, true, false);
        using var encode = _channel.Register<JsonElement, FormNumericId>("forms.numeric_id", _ => id);
        using var resolve = _channel.Register<JsonElement, FormSnapshot>("forms.by_numeric_id", arguments =>
        {
            Assert.Equal(id.Value, arguments.GetProperty("numericId").GetUInt32());
            return actor.Snapshot;
        });
        using var release = _channel.Register<JsonElement, bool>("forms.demote_reference", arguments =>
        {
            Assert.Equal(owner.FormId, arguments.GetProperty("otherId").GetUInt32());
            return arguments.GetProperty("allowActors").GetBoolean();
        });
        Assert.Equal(id, _channel.Query(new GetFormNumericId(actor)));
        var objects = new GameObjects(_channel);
        Assert.Equal(actor.FormId, objects.Query(new FormByNumericId<Actor>(id.Value))!.FormId);
        Assert.False(_channel.Execute(new DemoteReference(actor, owner)));
        Assert.True(_channel.Execute(new DemoteReference(actor, owner, true)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new PromoteReference(actor, owner) with { Related = actor }));
    }
}
