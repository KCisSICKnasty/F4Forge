using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormStatePreservesFlagsAndScopedIdentity()
    {
        var player = CreateActor(_channel);
        using var state = _channel.Register<JsonElement, object>("forms.state", arguments =>
        {
            Assert.Equal(player.FormId, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(player.Session, arguments.GetProperty("session").GetUInt64());
            return new { Flags = uint.MaxValue, IsInitialized = true, IsOnLocalMap = true };
        });
        using var classification = _channel.Register<JsonElement, object>("forms.classification",
            _ => new { IsPlayerReference = true, IsActor = true });
        using var properties = _channel.Register<JsonElement, ObjectState?>("forms.object_state", _ => null);
        using var map = _channel.Register<JsonElement, bool>("forms.set_on_local_map",
            arguments => arguments.GetProperty("visible").GetBoolean());

        var result = _channel.Query(new GetFormState(player));
        Assert.Equal(uint.MaxValue, result.Flags);
        Assert.True(result.IsInitialized);
        Assert.True(result.IsOnLocalMap);
        var type = _channel.Query(new GetFormClassification(player));
        Assert.True(type.IsPlayerReference);
        Assert.False(type.IsPlayer);
        Assert.Null(_channel.Query(new GetObjectState(player)));
        Assert.False(_channel.Execute(new SetFormOnLocalMap(player, false)));
    }
}
