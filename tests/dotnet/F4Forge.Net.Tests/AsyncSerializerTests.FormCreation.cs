using System.Text.Json;
using F4Forge.Net.Game.World;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Definitions;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class AsyncSerializerTests
{
    [Fact]
    public async Task FormCreationSharesOneDispatchWithTheBinarySerializer()
    {
        var channel = new NativeChannel(CreateBinary(), new TaggedSerializer());
        var lifetime = new PluginLifetime();
        try
        {
            var context = new PluginContext(Path.GetTempPath(), channel, channel, channel.Serializer,
                "FormsDemo.dll", lifetime);
            var onGameThread = false;
            string? queuedId = null;
            var calls = 0;
            using var world = channel.Register<object?, WorldReadiness>("game.world.get_readiness",
                _ => new WorldReadiness(1, true));
            using var thread = channel.Register<object?, bool>("threading.is_game_thread", _ => onGameThread);
            using var enqueue = channel.Register<JsonElement, bool>("threading.enqueue", data =>
            {
                Assert.Null(queuedId);
                queuedId = data.GetProperty("taskId").GetString();
                return true;
            });
            using var create = channel.Register<JsonElement, FormSnapshot>("forms.create_misc", data =>
            {
                Assert.True(onGameThread);
                Assert.Equal("Token Ω", data.GetProperty("fields").GetProperty("name").GetString());
                calls++;
                return new FormSnapshot(0xFF000002, 8, "MISC", "Token Ω", "", false, false, false);
            });
            var pending = new GameForms(context).CreateAsync(new MiscItemDefinition
            {
                Id = "Token",
                Name = "Token Ω",
                Lifetime = FormLifetime.Session
            });
            async Task<MiscItem> ObserveAsync()
            {
                return await pending;
            }

            var first = ObserveAsync();
            var second = ObserveAsync();
            Assert.NotNull(queuedId);
            channel.Publish("threading.execute", new { TaskId = queuedId });
            Assert.Equal(0, calls);
            onGameThread = true;
            channel.Publish("threading.execute", new { TaskId = queuedId });
            var items = await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Same(items[0], items[1]);
            Assert.Equal(1, calls);
        }
        finally
        {
            lifetime.Close();
            channel.DetachTransport();
            Destroy();
        }
    }
}
