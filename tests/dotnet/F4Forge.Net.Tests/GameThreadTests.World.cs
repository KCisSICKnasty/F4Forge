using System.Text.Json;
using F4Forge.Net.Game.World;
using F4Forge.Net.Game.World.Events;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Definitions;
using F4Forge.Net.Threading;

namespace F4Forge.Net.Tests;

public sealed partial class GameThreadTests
{
    private static readonly TimeSpan WorldTimeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task WorldWaitsDoNotBlockOrdinaryGameThreadWork()
    {
        _isGameThread = true;
        var state = new WorldReadiness(3, false);
        using var status = _channel.Register<object?, WorldReadiness>("game.world.get_readiness", _ => state);
        var thread = new GameThread(_context);
        var world = new GameWorld(_context);
        var waiting = world.WaitUntilReadyAsync();
        var calls = 0;
        var result = thread.RunWhenReadyAsync(() =>
        {
            Assert.True(_isGameThread);
            calls++;
            return 42;
        });

        Assert.Equal(7, await thread.RunAsync(() => 7));
        _channel.Publish(WorldReadyEvent.EventName, new WorldReadyEvent(2, true));
        Assert.False(waiting.IsCompleted);
        Assert.False(result.IsCompleted);
        Assert.Equal(0, calls);

        state = state with { IsReady = true };
        _channel.Publish(WorldReadyEvent.EventName, new WorldReadyEvent(3, true));
        await waiting.WaitAsync(WorldTimeout);
        Assert.Equal(42, await result.WaitAsync(WorldTimeout));
        Assert.Equal(1, calls);
        Assert.True(world.GetReadiness().IsReady);
        await world.WaitUntilReadyAsync().WaitAsync(WorldTimeout);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            thread.RunWhenReadyAsync<int>(() => throw new InvalidOperationException("Test failure.")));
    }

    [Fact]
    public async Task WorldDispatchChecksAgainAfterTravelStarts()
    {
        var state = new WorldReadiness(4, true);
        var suspended = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var status = _channel.Register<object?, WorldReadiness>("game.world.get_readiness", _ =>
        {
            if (!state.IsReady && _isGameThread)
            {
                suspended.TrySetResult();
            }
            return state;
        });
        var calls = 0;
        var task = new GameThread(_context).RunWhenReadyAsync(() =>
        {
            calls++;
        });
        state = state with { IsReady = false };
        ExecuteNextTask();
        await suspended.Task.WaitAsync(WorldTimeout);
        Assert.Equal(0, calls);
        state = state with { IsReady = true };
        _channel.Publish(WorldReadyEvent.EventName, new WorldReadyEvent(4, false));
        await task.WaitAsync(WorldTimeout);
        Assert.Equal(1, calls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UnloadingCancelsWaitingAndQueuedWork(bool alreadyReady)
    {
        var state = new WorldReadiness(5, alreadyReady);
        using var status = _channel.Register<object?, WorldReadiness>("game.world.get_readiness", _ => state);
        var calls = 0;
        var task = new GameThread(_context).RunWhenReadyAsync(() =>
        {
            calls++;
        });
        state = new WorldReadiness(6, true);
        _channel.Publish(WorldUnloadingEvent.EventName, new WorldUnloadingEvent(5));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task.WaitAsync(WorldTimeout));
        if (alreadyReady)
        {
            ExecuteNextTask();
        }
        Assert.Equal(0, calls);
    }

    [Fact]
    public async Task WorldIdChangeBeforeDispatchRejectsStaleWorkEvenWithoutNotification()
    {
        var state = new WorldReadiness(1, true);
        using var status = _channel.Register<object?, WorldReadiness>("game.world.get_readiness", _ => state);
        var task = new GameThread(_context).RunWhenReadyAsync(() => 1);
        state = new WorldReadiness(2, true);
        ExecuteNextTask();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task.WaitAsync(WorldTimeout));
    }

    [Fact]
    public async Task WorldWaitHonorsCallerCancellationAndPluginShutdown()
    {
        using var status = _channel.Register<object?, WorldReadiness>("game.world.get_readiness",
            _ => new WorldReadiness(7, false));
        var world = new GameWorld(_context);
        using var cancellation = new CancellationTokenSource();
        var first = world.WaitUntilReadyAsync(cancellation.Token);
        var second = world.WaitUntilReadyAsync();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => first.WaitAsync(WorldTimeout));
        Assert.False(second.IsCompleted);
        _lifetime.Close();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => second.WaitAsync(WorldTimeout));
        await _lifetime.Completion.WaitAsync(WorldTimeout);
    }

    [Fact]
    public async Task WorldEntryBetweenSnapshotAndSubscriptionDoesNotLoseTheWakeup()
    {
        _isGameThread = true;
        var ready = new WorldReadiness(1, true);
        var firstRead = true;
        using var status = _channel.Register<object?, WorldReadiness>("game.world.get_readiness", _ =>
        {
            if (!firstRead)
            {
                return ready;
            }

            firstRead = false;
            _channel.Publish(WorldReadyEvent.EventName, new WorldReadyEvent(1, true));
            return ready with { IsReady = false };
        });
        var result = await new GameThread(_context).RunWhenReadyAsync(() => 42).WaitAsync(WorldTimeout);
        Assert.Equal(42, result);
    }

    [Fact]
    public async Task FormCreationWaitsForWorldEntryAndIgnoresPrematureNotifications()
    {
        _isGameThread = true;
        var state = new WorldReadiness(1, false);
        var firstRecheck = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var sentEarlySignal = false;
        using var status = _channel.Register<object?, WorldReadiness>("game.world.get_readiness", _ =>
        {
            var snapshot = state;
            if (sentEarlySignal)
            {
                firstRecheck.TrySetResult();
            }
            return snapshot;
        });
        var calls = 0;
        using var create = _channel.Register<JsonElement, FormSnapshot>("forms.create_misc", _ =>
        {
            calls++;
            return new FormSnapshot(0xFF000022, 1, "MISC", "Token", "", false, false, false);
        });
        var definition = new MiscItemDefinition { Id = "Token", Lifetime = FormLifetime.Session };
        async Task<MiscItem> CreateItemAsync()
        {
            return await new GameForms(_context).CreateAsync(definition);
        }

        var task = CreateItemAsync();
        sentEarlySignal = true;
        _channel.Publish(WorldReadyEvent.EventName, new WorldReadyEvent(1, true));
        await firstRecheck.Task.WaitAsync(WorldTimeout);
        Assert.False(task.IsCompleted);
        Assert.Equal(0, calls);
        state = state with { IsReady = true };
        _channel.Publish(WorldReadyEvent.EventName, new WorldReadyEvent(1, true));
        var item = await task.WaitAsync(WorldTimeout);
        Assert.Equal(0xFF000022u, item.FormId);
        Assert.Equal(1, calls);
    }
}
