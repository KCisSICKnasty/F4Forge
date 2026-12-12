using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Saves;
using F4Forge.Net.Saves.Queries;

namespace F4Forge.Net.Tests;

public sealed partial class SaveDataChunkTests : IDisposable
{
    private readonly NativeChannel _channel = new(Create());

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Theory]
    [InlineData(0)]
    [InlineData(256)]
    [InlineData(257)]
    [InlineData(4096)]
    public void FacadeAndDirectQueriesReturnCompleteLists(int count)
    {
        var ids = Enumerable.Range(0, count).Select(index => $"Plugin{index:D5}").ToArray();
        var keys = ids.Select(id => id.PadRight(254, 'x') + "Ω").ToArray();
        var calls = 0;
        string[] Chunk(JsonElement request, string[] values)
        {
            calls++;
            var limit = request.GetProperty("limit").GetInt32();
            Assert.Equal(256, limit);
            var start = 0;
            if (request.TryGetProperty("after", out var cursor))
            {
                start = Array.IndexOf(values, cursor.GetString()) + 1;
                Assert.True(start > 0);
            }
            return values.Skip(start).Take(limit).ToArray();
        }

        using var keyRoute = _channel.Register<JsonElement, string[]>("saves.list_keys", request =>
        {
            Assert.Equal("Alpha", request.GetProperty("pluginId").GetString());
            return Chunk(request, keys);
        });
        using var idRoute = _channel.Register<JsonElement, string[]>("saves.list_plugins", request => Chunk(request, ids));
        var context = new PluginContext(@"C:\plugins", _channel, _channel, _channel.Serializer);
        var data = new GameSaveData(context, "Alpha");

        Assert.Equal(keys, data.GetKeys());
        Assert.Equal(keys, _channel.Query(new ListSaveDataKeys("Alpha")));
        Assert.Equal(ids, _channel.Query(new ListSaveDataPlugins()));
        Assert.Equal(3 * (count / 256 + 1), calls);
    }

    [Fact]
    public void RepeatedChunkCannotLoopForever()
    {
        var chunk = Enumerable.Range(0, 256).Select(index => $"Key{index:D3}").ToArray();
        using var route = _channel.Register<JsonElement, string[]>("saves.list_keys", _ => chunk);
        Assert.Throws<InvalidDataException>(() => _channel.Query(new ListSaveDataKeys("Alpha")));
    }

    public void Dispose()
    {
        Destroy();
    }
}
