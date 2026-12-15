# Creating forms

Use `GameForms` in `F4Forge.Net.Objects` after game data is ready.
Creation during a loading screen fails immediately. Retry after the loading
menu closes. Before changing inventory, also check that the player has entered
a cell and game systems are updating.
The facade schedules creation on the shared game thread. A plugin can import
`F4Forge.Net.Objects.Definitions` and use the same method for every supported type.

```csharp
var forms = new GameForms(context);
var definition = new MiscItemDefinition
{
    Id = "Token",
    Name = "Token",
    Weight = 0,
    Value = 25,
    Lifetime = FormLifetime.Session
};

MiscItem token = await forms.CreateAsync(definition);
MiscItem sample = await forms.CreateAsync(definition with
{
    Id = "Sample",
    Name = "Sample",
    Value = 0
}).WithForm(token);
```

The first await starts the operation. Multiple awaits of one builder share the
same task. `WithForm` returns a separate builder and requires a source of the
same type, plugin scope and game session. An omitted field keeps its factory
or source value. An explicit zero overrides the source.

| Definition | Result | Creation behavior |
| --- | --- | --- |
| `MiscItemDefinition` | `MiscItem` | Optionally copy a MISC record and override name, model, weight and value. |
| `KeywordDefinition` | `Keyword` | Create or copy a KYWD with its own editor ID. |
| `GlobalDefinition` | `Global` | Initialize a GLOB from a source value or an explicit finite number. |
| `FormListDefinition` | `FormList` | Start empty or copy resolved FLST entries into an independent array. |
| `ConstructibleObjectDefinition` | `ConstructibleObject` | Create a COBJ recipe or copy a recipe with independent ingredient storage. |

The plugin save ID and local `Id` identify each declaration. Pass a stable
`saveId` to the constructor if the plugin assembly may be renamed. Within a
session the same declaration returns the registered form. Changing the type,
source, lifetime or overrides under the same key fails. A registration failure
releases the draft and allows a retry.

## Recipes

Use the workbench's existing keyword for a recipe that belongs at that bench.
The output can be an inventory item or an object modification. A recipe can
require inventory items and crafting components.

```csharp
var recipe = await forms.CreateAsync(new ConstructibleObjectDefinition
{
    Id = "TokenRecipe",
    CreatedItem = token,
    BenchKeyword = bench,
    Count = 2,
    RequiredItems = [new RecipeIngredient(material, 3)],
    Lifetime = FormLifetime.Session
});

var copy = await forms.CreateAsync(new ConstructibleObjectDefinition
{
    Id = "TokenRecipeCopy",
    Count = 1,
    RequiredItems = [],
    Lifetime = FormLifetime.Session
}).WithForm(recipe);
```

Read the result on the game thread with `GetConstructibleObject`. Omitting
`RequiredItems` copies the source requirements. An empty list clears them.
Cloning recipes with condition chains or category filters is rejected.

## Lifetimes and saves

- `Session` tracks the declaration for the current session only.
- `Persistent` is the default. The SDK stores a signature and FormID under
  `forms.v1.<Id>`. The native module stores the full declarations and inventory
  counts in the same F4SE co-save under `F4Forge.Forms`. Reserve that namespace
  for the framework. Runtime-created dependencies must also be persistent.

Both modes require a registered FormID. Engine-temporary records are excluded
because `TESForm::SetTemporary` can remove the entry used by FormID lookups.

After a successful load, the game thread waits for the loading menu to close
before restoring declarations in dependency order. The framework remaps
file-backed dependencies through F4SE. A missing dependency or an occupied
ID fails that declaration and its dependents without replacing another form.
Inspect `F4Forge.log` for failures. Subscribe to `FormsRestoredEvent` before
loading and resolve fresh wrappers in the new session. The same declaration
can also be awaited again after restoration. Declare forms on each new game.

The framework tracks quantities of persistent MISC items on the player and
in resolvable containers observed through change events. It replenishes only
the difference from the saved count. Individual stack metadata, dropped
references and unavailable container owners cannot be reconstructed from a
count. The pre-save snapshot of globals and form lists requires a game-thread
save notification. An old co-save containing only IDs needs the plugin to
declare its forms again.

## Registering a native record type

Each translation unit in [forms/types](../native/src/modules/forms/types) declares a
`FormTypeRegistration`. The declaration supplies the four-character signature, the
stable route and the factory. The host registers these routes at startup and owns
their lifetime. A duplicate signature fails startup and rolls back the registrations.

Use `ArchiveRules.visitFields` for dependencies that must exist before creation.
Use `visitState` for saved links that can be restored after all records exist.
The form list implementation illustrates the latter case. Optional callbacks capture
and restore state or identify the bound object whose inventory counts are tracked.
The archive contains only copied values. Each host supplies the callbacks again
when it decodes a record.

## In-game checks

Run the suite with the test mod enabled in the selected MO2 profile.

```powershell
.\scripts\game-tests.ps1 -ModOrganizerDirectory $mo -Profile Default -Filter 'FormCreation.*' -MaxRestarts 0 -HangTimeoutSeconds 10
```

Set `$mo` to the MO2 instance directory. The runner starts `coc QASmoke`
from the main menu. It waits for the loading screen to close, game updates
to resume and the player to enter a cell. Each transition appears in
`F4Forge.log`. Check the run's `done.json` for a null `error` and the
expected number of completed tests. A startup timeout can leave zero results.

The optional `FormPersistence` suite requires two separate processes. Set
`F4FORGE_FORMS_TEST_SAVE` to a new name such as `F4ForgeForms_<timestamp>`
with a numeric suffix, run `FormPersistence.WriteDisposableSave` in QASmoke,
then run `FormPersistence.ReadDisposableSave` with `-StartCommand "load $env:F4FORGE_FORMS_TEST_SAVE"`.
Use an isolated profile and a unique name to avoid overwriting a save.

1. Create and copy a MISC item. Check both names, values and weights in Pip-Boy.
2. Repeat the declaration after a plugin reload and compare the returned FormIDs.
3. Put copies in a container and the player inventory. Save, exit the game,
   restart, reload and compare both quantities and identities.
4. Load a second save and start a new game. Confirm that no previous session
   wrappers can be used as clone sources.
