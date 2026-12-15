using System.Diagnostics;
using System.Reflection;
using F4Forge.Net.Diagnostics.Queries;
using F4Forge.Net.Game.State.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Net.UI.Queries;
using F4Forge.Testing.Coverage;
using F4Forge.Testing.Discovery;
using F4Forge.Testing.Hosting;
using F4Forge.Testing.Results;

namespace F4Forge.Testing.Running;

/// <summary>
/// One game session of a run: wait for the world, run the selected tests that have no result
/// yet, write coverage and quit. A run interrupted by a crash continues in the next session.
/// </summary>
public sealed class GameTestSession
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(500);

    private readonly IGameTestHost _host;
    private readonly GameTestRunSettings _settings;
    private readonly GameTestResultStore _store;

    /// <summary>Creates a session that writes to <paramref name="store"/>.</summary>
    public GameTestSession(IGameTestHost host, GameTestRunSettings settings, GameTestResultStore store)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(store);
        _host = host;
        _settings = settings;
        _store = store;
    }

    /// <summary>Runs the tests of <paramref name="testAssembly"/>. Errors end the run with <c>done.json</c> describing them.</summary>
    public async Task RunAsync(Assembly testAssembly, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(testAssembly);
        try
        {
            var tests = GameTestCatalog.Discover(testAssembly, TimeSpan.FromSeconds(_settings.DefaultTimeoutSeconds));
            await WaitForWorldAsync(cancellationToken);
            var frameworkRoutes = _host.Messages.Query(new GetRegisteredMethods());
            await RunTestsAsync(tests, cancellationToken);

            var results = _store.ReadResults();
            var contracts = ContractCatalog.Load(typeof(IMessageChannel).Assembly);
            _store.WriteCoverage(CoverageReport.Build(frameworkRoutes, _settings.IgnoredRoutes, contracts, results));
            Finish(GameTestRunSummary.From(_settings.RunId, results));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _host.Log("In-game test run cancelled.");
            return;
        }
        catch (Exception exception)
        {
            _host.Log($"In-game test run failed: {exception}");
            Finish(GameTestRunSummary.From(_settings.RunId, _store.ReadResults(), exception.Message));
        }

        if (_settings.QuitWhenDone)
        {
            await _host.ExecuteConsoleCommandAsync("qqq", cancellationToken);
        }
    }

    private async Task RunTestsAsync(IReadOnlyList<GameTestCase> tests, CancellationToken cancellationToken)
    {
        var filter = new TestNameFilter(_settings.Filter);
        var finished = _store.ReadResults().Select(result => result.Test).ToHashSet(StringComparer.Ordinal);
        var pending = tests.Where(test => filter.Matches(test.Name) && !finished.Contains(test.Name)).ToArray();
        _host.Log($"In-game tests: {pending.Length} to run, {finished.Count} already finished in run {_settings.RunId}.");

        var runner = new GameTestRunner(_host);
        for (var index = 0; index < pending.Length; index++)
        {
            var test = pending[index];
            _store.WriteProgress(test.Name, index, pending.Length);
            var result = await runner.RunAsync(test, cancellationToken);
            _store.AppendResult(result);
            if (result.Status != GameTestStatus.Passed)
            {
                _host.Log($"{test.Name}: {result.Status} {result.Message}");
            }
        }
        _store.WriteProgress(null, pending.Length, pending.Length);
    }

    private void Finish(GameTestRunSummary summary)
    {
        _store.WriteDone(summary);
        _host.Log($"In-game tests finished: {summary.Passed} passed, {summary.Failed} failed, " +
                  $"{summary.Timeout} timed out, {summary.Skipped} skipped, {summary.Crashed} crashed.");
    }

    private enum WorldState
    {
        WaitingForData,
        LoadingScreen,
        MainMenu,
        UpdatesSuspended,
        WaitingForCell,
        Playing
    }

    private async Task WaitForWorldAsync(CancellationToken cancellationToken)
    {
        using var startup = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        startup.CancelAfter(TimeSpan.FromSeconds(_settings.StartupTimeoutSeconds));
        WorldState? previous = null;
        try
        {
            var command = _settings.StartCommand;
            var settleTime = TimeSpan.FromSeconds(_settings.SettleSeconds);
            var playing = new Stopwatch();
            while (true)
            {
                startup.Token.ThrowIfCancellationRequested();
                var state = await ReadWorldStateAsync(startup.Token);
                if (state != previous)
                {
                    _host.Log($"In-game tests: world state changed to {state}.");
                }
                if (state == WorldState.Playing)
                {
                    // Never start a second world after a hot reload or a manual load.
                    command = null;
                    playing.Start();
                    if (playing.Elapsed >= settleTime)
                    {
                        _host.Log("In-game tests: loading menus closed and game systems updating.");
                        return;
                    }
                }
                else
                {
                    playing.Reset();
                    // The menu can appear briefly while another load is already starting.
                    if (state == WorldState.MainMenu && previous == state && command is { Length: > 0 })
                    {
                        _host.Log($"In-game tests: starting the world with '{command}'.");
                        await _host.ExecuteConsoleCommandAsync(command, startup.Token);
                        _host.Log("In-game tests: start command submitted.");
                        command = null;
                    }
                }
                previous = state;
                await Task.Delay(PollInterval, startup.Token);
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"The game world was not ready within {_settings.StartupTimeoutSeconds} s. " +
                $"Last observed state: {previous?.ToString() ?? "unknown"}.");
        }
    }

    private Task<WorldState> ReadWorldStateAsync(CancellationToken cancellationToken)
    {
        if (!_host.Messages.Call<bool>("runtime.data_ready", null))
        {
            return Task.FromResult(WorldState.WaitingForData);
        }
        return _host.RunOnGameThreadAsync(() =>
        {
            try
            {
                // A player cell can already exist while the loading screen still pumps messages.
                if (!_host.Messages.Query(new IsGameDataLoaded()))
                {
                    return WorldState.WaitingForData;
                }
                if (_host.Messages.Query(new IsMenuOpen("LoadingMenu")))
                {
                    return WorldState.LoadingScreen;
                }
                if (_host.Messages.Query(new IsMenuOpen("MainMenu")))
                {
                    return WorldState.MainMenu;
                }
                if (!_host.Messages.Query(new ShouldGameSystemsUpdate()))
                {
                    return WorldState.UpdatesSuspended;
                }
                var objects = new GameObjects(_host.Messages);
                var player = objects.Query(new GetPlayer());
                return player is not null && _host.Messages.Query(new GetReferenceSnapshot(player)).CellFormId != 0
                    ? WorldState.Playing
                    : WorldState.WaitingForCell;
            }
            catch (MessageException)
            {
                // Form access fails while data or a save is still loading.
                return WorldState.WaitingForCell;
            }
        }, cancellationToken);
    }
}
