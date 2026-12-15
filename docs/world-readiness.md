# World readiness

Use `GameThread.RunWhenReadyAsync` when a synchronous engine operation needs a
loaded world. Use [`GameThread.RunAsync`](async-lifecycle.md) for operations
that can run in the main menu, including queries about loading progress.

```csharp
using F4Forge.Net.Game.World;
using F4Forge.Net.Objects;
using F4Forge.Net.Player.Queries;
using F4Forge.Net.Threading;

var thread = new GameThread(context);
var objects = new GameObjects(context.Messages);
var playerId = await thread.RunWhenReadyAsync(
    () => objects.Query(new GetPlayer())?.FormId,
    cancellationToken);
```

Keep the delegate synchronous. Return copied values and resolve game objects
again after loading a save. Do not block a channel handler with `.Wait()` or
`.Result`. For asynchronous work that just needs to wait for world entry,
use `await new GameWorld(context).WaitUntilReadyAsync(cancellationToken)`.
A continuation after `await` may run on a different thread and the world can
change again. Put engine access inside the scheduled delegate.

## Conditions and lifetime

The native monitor observes F4Forge's lifecycle, menu, player cell and form
events. New games wait for loaded game data. A player cell change can also start a
probe from idle, covering console travel such as `coc QASmoke` from the main menu.
The cell event alone cannot authorize access or skip restoration. Save loads also require a
successful load and completion of persistent form restoration for the current
form session. The shared game-thread dispatcher checks the UI, closed main
and loading menus, the player, the player's parent cell and the forms session.
A delayed retry covers player placement after the final menu event. The timer
only requests a check. Elapsed time cannot make a world ready.

A call made before entering a world targets the next load attempt. Returning
to the main menu, starting another world, failing the load or unloading game
data cancels pending work for the old world. Plugin shutdown and caller
cancellation also end pending waits. Cancellation cannot interrupt a running
delegate. A temporary loading screen suspends work for the same world.

Readiness does not imply that the player can interact, that all 3D assets
are loaded or that a quest has reached a specific stage. Check additional
operation requirements in the owning subsystem or plugin.

## Events and queries

| .NET contract | Wire name | Behavior |
| --- | --- | --- |
| `GetWorldReadiness` | `game.world.get_readiness` | Returns `WorldId` and `IsReady`. Background callers see a snapshot. The game thread checks live conditions before execution. |
| `WorldReadyEvent` | `game.world.ready` | Delivered on the game thread. `FirstEntry` is true once per new game or loaded save and false when the same world resumes. |
| `WorldUnloadingEvent` | `game.world.unloading` | Invalidates the previous `WorldId`, including a failed load. The publisher can run on another thread. |

`WorldId` identifies a load attempt within the running framework. Keep it
separate from form session IDs and persistent save identifiers. Events have
no replay. A plugin that starts in a running game can query
`new GameWorld(context).GetReadiness()` or schedule work directly.

## Declaring forms

Awaiting a [`GameForms.CreateAsync`](../sdk/dotnet/src/F4Forge.Net/Objects/GameForms.cs)
request waits for readiness automatically. Register persistent definitions
once for each world, as in [LegendaryEnchantment](../examples/LegendaryEnchantment/Plugin.cs).

```csharp
using F4Forge.Net.Game.World.Events;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Definitions;

var forms = new GameForms(context);
context.Subscribe<WorldReadyEvent>(async (world, token) =>
{
    if (!world.FirstEntry)
    {
        return;
    }

    await forms.CreateAsync(new KeywordDefinition { Id = "ExampleTag" }, token);
});
```

## Verification

Build and run the standalone lifecycle checks from the repository root.

```powershell
xmake build -P native/src/tests/game -j 2 F4Forge.WorldReadinessTests
xmake run -P native/src/tests/game F4Forge.WorldReadinessTests
dotnet test tests/dotnet/F4Forge.Net.Tests/F4Forge.Net.Tests.csproj -c Release
```

In Fallout 4, verify console travel from the main menu, a new game, a successful save load, fast travel, a
return to the main menu and a second save load. Expect one registration
per entered world and no extra registration from travel. Check cancellation
by starting a load while a world-dependent task is waiting.

The design draws on the [House Rules lifecycle](https://github.com/northaxosky/fallout4-house-rules/blob/7b072a828a01f41671ef15fa727daab0e55201c4/src/Gameplay/Lifecycle.cpp)
and the [Perk Conditions Framework player and cell checks](https://github.com/SilentlyGayming/PerkConditionsFrameworkF4/blob/05d5ad0230445642f99007cee0a4c14bafeb0f8c/src/main.cpp#L246-L267).
