# Game state, time and awards

Use the three plugin-scoped facades to run operations on the game thread.
They use the shared dispatcher and accept an optional cancellation token.
Cancellation can prevent a queued call from starting. It cannot undo a completed call.

```csharp
using F4Forge.Net.Game.Awards;
using F4Forge.Net.Game.State;
using F4Forge.Net.Game.Time;

var state = new GameState(context);
var time = new GameTime(context);
var awards = new GameAwards(context);

if (await state.IsGameDataLoadedAsync())
{
    uint month = await time.GetMonthAsync();
    float hours = await time.GetHoursPassedAsync();
    bool earned = await awards.IsUltimateAwardEarnedAsync();
}
```

Each row below names a [typed operation](operations.md). Append `Async` for
the corresponding facade method. For several reads in one game-thread callback,
use the operations directly with the plugin's message channel.

```csharp
using F4Forge.Net.Game.Time.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Threading;

var thread = new GameThread(context);
var multipliers = await thread.RunAsync(() =>
{
    float current = context.Messages.Query(new GetGlobalTimeMultiplier());
    float target = context.Messages.Query(new GetGlobalTimeMultiplierTarget());
    return (current, target);
});
```

The native routes check the calling thread, including direct channel calls.
They resolve the engine's timer, calendar, main object and awards provider on
demand. All four `GetSingleton` calls stay in C++. No pointer crosses the channel.

## GameTime

| Operation | Channel method | Result |
| --- | --- | --- |
| `GetAiTimer` | `game.time.get_ai_timer` | Raw AI timer as a float |
| `GetGlobalTimeMultiplier` | `game.time.get_global_multiplier` | Current multiplier |
| `GetGlobalTimeMultiplierTarget` | `game.time.get_global_multiplier_target` | Target multiplier |
| `SetGlobalTimeMultiplier(multiplier, immediate)` | `game.time.set_global_multiplier` | Acknowledgement |
| `GetHoursPassed` | `game.time.get_hours_passed` | Elapsed game hours, including fractions |
| `GetMonth` | `game.time.get_month` | Unsigned month index, January is 0 |

The multiplier must be finite and nonnegative. Zero can stop time. Set
`immediate` to `true` for an immediate change or `false` to let the engine
transition to the target. This affects the entire game and persists beyond
the call. The SDK never restores a previous multiplier automatically.

A missing timer on write or a missing calendar on read produces a channel
error. When the calendar exists but individual globals are missing,
CommonLibF4 supplies 24 hours for missing elapsed days and 8 for a missing month.

## GameState

| Operation | Channel method | Result |
| --- | --- | --- |
| `IsGameDataLoaded` | `game.state.is_data_loaded` | Game data loaded flag |
| `ShouldGameSystemsUpdate` | `game.state.should_systems_update` | Independent update flag |
| `ProcessPlayerPosition(phase, noLoadScreen)` | `game.state.process_player_position` | `EventNotifyControl.Continue` or `Stop` |

`ProcessPlayerPosition` calls `Main::ProcessEvent` once with the current
player as the event source. It requires loaded data, a main object and a
player. The handler receives one of the five `PlayerPositionPhase` values
and the loading screen flag. No other sink is notified by the route.
Use this command only during a matching engine transition. Replaying a
phase can repeat side effects. The return value is the sink's notification
decision and gives no indication of whether the player moved.

## GameAwards

| Operation | Channel method | Result |
| --- | --- | --- |
| `IsUltimateAwardEarned` | `game.awards.is_ultimate_earned` | Provider's ultimate award status |
| `UnlockAward(awardId)` | `game.awards.unlock` | Acknowledgement |
| `ClearAward(awardId)` | `game.awards.clear` | Acknowledgement |
| `InitializeAwardSystem` | `game.awards.initialize` | Acknowledgement |
| `RegisterAwardSystem` | `game.awards.register` | Acknowledgement |
| `DestroyAwardSystem` | `game.awards.destroy` | Acknowledgement |

An acknowledgement of `true` means the native void call returned.
The base awards provider can ignore requests and report `false`.
Platform support and valid IDs depend on the active provider. Use only
known IDs for that provider. The channel checks the range 0 through
2,147,483,647. Unlocking or clearing an award can affect a platform account.

The game owns the provider. Its initialization, registration and teardown
affect all plugins. F4Forge never invokes these methods automatically.
Ordinary plugins should leave the provider lifecycle to the game.

## Verification

Run the standalone C++ suites from the repository root.

```powershell
xmake f -P native/src/tests/game -m releasedbg -y
xmake -P native/src/tests/game -j 2
xmake run -P native/src/tests/game -a
dotnet test tests/dotnet/F4Forge.Net.Tests/F4Forge.Net.Tests.csproj -c Release
```

The standalone tests drive the production routes through the channel with
test doubles. The managed tests check typed calls through the native transport.
The `GameTime`, `GameState` and `GameAwards` in-game suites perform only reads.
They leave the multiplier, positioning sequence and platform account untouched.
