# Forms and game data

The [delivery plan](forms-and-game-data-plan.md) covers the 263 declarations in
[the subsystem checklist](api-by-subsystem.md#forms-and-game-data). This slice
adds 30 queries and six commands. Some routes invoke several CommonLibF4
methods. The checklist also counts overloads and previously implemented
lookups verified in the existing forms module.

## Calling the SDK

Use a plugin's message channel on the game thread after game data is ready.
If the caller is outside the game thread, put the synchronous block inside
`GameThread.RunAsync`. Resolve identities again after loading a save.

```csharp
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

var objects = new GameObjects(context.Messages);
var item = objects.Query(new FormByPlugin<Form>("Fallout4.esm", 0x23736));
if (item is not null)
{
    var state = context.Messages.Query(new GetFormState(item));
    var source = context.Messages.Query(new GetFormSource(item));
    var text = context.Messages.Query(new GetFormText(item));
}
```

- `GetFormState` reads base-record playability without instance overrides.
  `GetFormClassification` distinguishes player base (7) and reference (20).
  `GetObjectState` returns null for a form without TESObject properties.
- File indices are zero-based. Regular files use 0–253 and light files use
  0–4095. An unknown index is null. A known inactive file can have index 255.
  `GetFormSource` only returns a local ID when the active origin owns the ID.
- Full name and editor ID lengths use engine units. An absent description
  yields null. An empty description remains an empty string. `SetFormFullName`
  edits a shared record and requires a writable name component. Use
  `GetFormText` to read the current value after an edit.
- `GetFormListIndex` counts script additions first. `GetFormListEntries`
  visits base entries first, so an engine index cannot serve as a page offset.
  `AddFormListEntry` returns false for duplicates and direct self-insertion.
- Keyword slot operations use the reference's base record. `SetFormKeyword`
  edits the supplied reference or record and returns effective membership.
  An inherited keyword can still be present after removing a reference keyword.
  Typed group IDs follow [KeywordType](../native/lib/commonlibf4/include/RE/K/KeywordType.h).
- Default manager indices follow [DEFAULT_OBJECT](../native/lib/commonlibf4/include/RE/D/DEFAULT_OBJECT.h).
  They are distinct from DFOB records. Use `GetDefaultObject<TForm>` for a
  slot and `ResolveDefaultObject<TForm>` for a record.
- Extra data type IDs follow [EXTRA_DATA_TYPE](../native/lib/commonlibf4/include/RE/E/EXTRA_DATA_TYPE.h).
  The returned display name comes from the reference's extra data only.
- Conditions belong to a recipe, perk or magic effect. Supply both subject
  and target. An item index selects one condition. An excluded function
  applies to the whole list. The two options cannot be combined.
- Promotion and demotion use the engine's dynamic persistence manager.
  Retain the same owner for demotion. Actor demotion requires explicit opt-in.
  Neither operation schedules automatic reversal on plugin shutdown.
- Check all changes to shared records, lists and persistence on a disposable
  save. Save persistence and behavior after unloading a plugin are unverified.

## Operation index

| SDK operation | Kind | Route | Native implementation |
| --- | --- | --- | --- |
| [`AddFormListEntry`](../sdk/dotnet/src/F4Forge.Net/Objects/Commands/AddFormListEntry.cs) | Command | `forms.add_list_entry` | [keyword_slots.cpp](../native/src/modules/forms/keyword_slots.cpp) |
| [`DemoteReference`](../sdk/dotnet/src/F4Forge.Net/Objects/Commands/DemoteReference.cs) | Command | `forms.demote_reference` | [form_components.cpp](../native/src/modules/forms/form_components.cpp) |
| [`PromoteReference`](../sdk/dotnet/src/F4Forge.Net/Objects/Commands/PromoteReference.cs) | Command | `forms.promote_reference` | [form_components.cpp](../native/src/modules/forms/form_components.cpp) |
| [`SetFormFullName`](../sdk/dotnet/src/F4Forge.Net/Objects/Commands/SetFormFullName.cs) | Command | `forms.set_full_name` | [form_text.cpp](../native/src/modules/forms/form_text.cpp) |
| [`SetFormKeyword`](../sdk/dotnet/src/F4Forge.Net/Objects/Commands/SetFormKeyword.cs) | Command | `forms.set_keyword` | [keyword_slots.cpp](../native/src/modules/forms/keyword_slots.cpp) |
| [`SetFormOnLocalMap`](../sdk/dotnet/src/F4Forge.Net/Objects/Commands/SetFormOnLocalMap.cs) | Command | `forms.set_on_local_map` | [form_state.cpp](../native/src/modules/forms/form_state.cpp) |
| [`CheckFormConditions`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/CheckFormConditions.cs) | Query | `forms.check_conditions` | [conditions.cpp](../native/src/modules/forms/conditions.cpp) |
| [`FormByNumericId`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/FormByNumericId.cs) | Query | `forms.by_numeric_id` | [form_components.cpp](../native/src/modules/forms/form_components.cpp) |
| [`GetCollectedKeywords`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetCollectedKeywords.cs) | Query | `forms.collected_keywords` | [catalog.cpp](../native/src/modules/forms/catalog.cpp) |
| [`GetDefaultObject`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetDefaultObject.cs) | Query | `forms.default_object` | [defaults.cpp](../native/src/modules/forms/defaults.cpp) |
| [`GetDefaultObjectSlot`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetDefaultObjectSlot.cs) | Query | `forms.default_slot` | [defaults.cpp](../native/src/modules/forms/defaults.cpp) |
| [`GetFormClassification`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormClassification.cs) | Query | `forms.classification` | [form_state.cpp](../native/src/modules/forms/form_state.cpp) |
| [`GetFormComponents`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormComponents.cs) | Query | `forms.components` | [form_components.cpp](../native/src/modules/forms/form_components.cpp) |
| [`GetFormConditions`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormConditions.cs) | Query | `forms.conditions` | [conditions.cpp](../native/src/modules/forms/conditions.cpp) |
| [`GetFormDetails`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormDetails.cs) | Query | `forms.details` | [catalog.cpp](../native/src/modules/forms/catalog.cpp) |
| [`GetFormFactory`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormFactory.cs) | Query | `forms.factory` | [defaults.cpp](../native/src/modules/forms/defaults.cpp) |
| [`GetFormListIndex`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormListIndex.cs) | Query | `forms.list_index` | [keyword_slots.cpp](../native/src/modules/forms/keyword_slots.cpp) |
| [`GetFormNumericId`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormNumericId.cs) | Query | `forms.numeric_id` | [form_components.cpp](../native/src/modules/forms/form_components.cpp) |
| [`GetFormSource`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormSource.cs) | Query | `forms.source` | [game_files.cpp](../native/src/modules/forms/game_files.cpp) |
| [`GetFormState`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormState.cs) | Query | `forms.state` | [form_state.cpp](../native/src/modules/forms/form_state.cpp) |
| [`GetFormSubTagText`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormSubTagText.cs) | Query | `forms.subtag_text` | [catalog.cpp](../native/src/modules/forms/catalog.cpp) |
| [`GetFormText`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormText.cs) | Query | `forms.text` | [form_text.cpp](../native/src/modules/forms/form_text.cpp) |
| [`GetFormTypes`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetFormTypes.cs) | Query | `forms.types` | [catalog.cpp](../native/src/modules/forms/catalog.cpp) |
| [`GetGameFile`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetGameFile.cs) | Query | `forms.file` | [game_files.cpp](../native/src/modules/forms/game_files.cpp) |
| [`GetGameFileIndices`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetGameFileIndices.cs) | Query | `forms.file_indices` | [catalog.cpp](../native/src/modules/forms/catalog.cpp) |
| [`GetKeywordIndex`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetKeywordIndex.cs) | Query | `forms.keyword_index` | [keyword_slots.cpp](../native/src/modules/forms/keyword_slots.cpp) |
| [`GetKeywordSlots`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetKeywordSlots.cs) | Query | `forms.keyword_slots` | [keyword_slots.cpp](../native/src/modules/forms/keyword_slots.cpp) |
| [`GetLoadedGameFile`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetLoadedGameFile.cs) | Query | `forms.loaded_file` | [game_files.cpp](../native/src/modules/forms/game_files.cpp) |
| [`GetObjectState`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetObjectState.cs) | Query | `forms.object_state` | [form_state.cpp](../native/src/modules/forms/form_state.cpp) |
| [`GetReferenceExtraData`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetReferenceExtraData.cs) | Query | `forms.reference_extras` | [reference_extras.cpp](../native/src/modules/forms/reference_extras.cpp) |
| [`GetTypedKeywordIndex`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/GetTypedKeywordIndex.cs) | Query | `forms.typed_keyword_index` | [keyword_slots.cpp](../native/src/modules/forms/keyword_slots.cpp) |
| [`HasKeywordText`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/HasKeywordText.cs) | Query | `forms.keyword_text` | [keyword_slots.cpp](../native/src/modules/forms/keyword_slots.cpp) |
| [`HasReferenceExtraData`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/HasReferenceExtraData.cs) | Query | `forms.has_reference_extra` | [reference_extras.cpp](../native/src/modules/forms/reference_extras.cpp) |
| [`IsChildFormType`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/IsChildFormType.cs) | Query | `forms.is_child_type` | [catalog.cpp](../native/src/modules/forms/catalog.cpp) |
| [`IsFormIdInUse`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/IsFormIdInUse.cs) | Query | `forms.id_in_use` | [game_files.cpp](../native/src/modules/forms/game_files.cpp) |
| [`ResolveDefaultObject`](../sdk/dotnet/src/F4Forge.Net/Objects/Queries/ResolveDefaultObject.cs) | Query | `forms.resolve_default` | [defaults.cpp](../native/src/modules/forms/defaults.cpp) |

## Verification

Standalone tests cover SDK messages, argument boundaries and session checks.
The native file test also exercises thread rejection and registration cleanup.
The [game tests](../tests/game/F4Forge.GameTests/Objects/) compile separately.
Run them with loaded game data, then verify edits against an isolated save.
The game tests have not been run in Fallout 4.
