using System.Runtime.InteropServices;
using F4Forge.Net.Diagnostics;
using F4Forge.Net.Interop;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Tests;

public sealed partial class GameThreadDispatchTests : IAsyncLifetime
{
    private readonly NativeChannel _channel = new(Create());
    private readonly PluginLifetime _lifetime = new();
    private readonly List<Dispatch> _queued = [];
    private bool _gameThread;
    private int _callbacks;

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    private sealed record Dispatch(string TaskId);

    [Fact]
    public async Task BurstUsesOneCallbackPerNotificationAndDetachesAtShutdown()
    {
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => _gameThread);
        using var enqueue = _channel.Register<Dispatch, bool>("threading.enqueue", request =>
        {
            _queued.Add(request);
            return true;
        });
        using var diagnostics = _channel.Register<DiagnosticRecord, bool>("diagnostics.record", record =>
        {
            if (record.Kind == "event.handle" && record.Name == "threading.execute")
            {
                _callbacks++;
            }
            return true;
        });
        var context = new PluginContext(@"C:\plugins\Burst", new ScopedChannel(_channel, _lifetime),
            new ScopedEvents(_channel, _lifetime), _channel.Serializer, lifetime: _lifetime);
        var scheduler = new GameThread(context);
        const int count = 256;
        var executions = 0;
        var tasks = Enumerable.Range(0, count).Select(index => scheduler.RunAsync(() =>
        {
            executions++;
            return index;
        })).ToArray();

        Assert.Equal(count, _queued.Count);
        _channel.Publish("threading.execute", _queued[0]);
        Assert.Equal(1, _callbacks);
        Assert.Equal(0, executions);

        _gameThread = true;
        foreach (var request in _queued.AsEnumerable().Reverse())
        {
            _channel.Publish("threading.execute", request);
        }
        _channel.Publish("threading.execute", _queued[0]);
        var results = await Task.WhenAll(tasks).WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(Enumerable.Range(0, count), results);
        Assert.Equal(count, executions);
        Assert.Equal(count + 2, _callbacks);

        _gameThread = false;
        var pending = scheduler.RunAsync(() => ++executions);
        _lifetime.Close();
        await _lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(pending.IsCanceled);
        _gameThread = true;
        _channel.Publish("threading.execute", _queued[^1]);
        Assert.Equal(count, executions);
        Assert.Equal(count + 2, _callbacks);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        _lifetime.Close();
        await _lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Destroy();
    }
}
