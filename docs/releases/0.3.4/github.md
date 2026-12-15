## F4Forge 0.3.4

C# plugins can now keep data with a save, register persistent items and crafting recipes, and wait for the world to finish loading. This release also adds in-game settings, control over individual inventory stacks, and new APIs for actors, cameras, menus, and game records.

### Upgrading from 0.3.3

- **Players** — Install `F4Forge-0.3.4.zip` with a mod manager or replace `Data/F4SE/Plugins/F4Forge.dll`. Keep managed plugins in `Data/F4ForgeNet/`. F4SE and the .NET 10 x64 Runtime are required. Dear Modding UI is optional.
- **Breaking change for Papyrus callbacks** — `GamePapyrusFunctions.RegisterAsync` now passes `PapyrusValue[]` instead of `JsonElement[]`. Check each argument's `Kind` and read its matching property, such as `Integer` or `Text`. Rebuild plugins that register Papyrus functions against SDK 0.3.4.
- **Form lookups** — Pass a plugin filename and a plugin-local ID. Regular IDs must fit in 24 bits and light-plugin IDs in 12 bits. Oversized IDs are rejected to prevent a lookup from crossing into another plugin. Inactive files return no match.

### Public .NET SDK

| Exported types | 0.3.3 | 0.3.4 | Added |
| --- | ---: | ---: | ---: |
| Concrete queries | 11 | 197 | 186 |
| Concrete commands | 2 | 179 | 177 |
| Game events | 14 | 26 | 12 |
| Other public types | 61 | 210 | 149 |
| **Total** | **88** | **612** | **524** |

Counts come from the two compiled SDKs. Each generic definition counts once. Some new types give existing operations a typed API. The complete list appears below.

### Configuration and hot reload

- Bind per-plugin settings through `PluginContext.Config`, with defaults, descriptions, allowed values, ranges, and change notifications. The configuration store can also be used independently of file storage.
- UTF-8 files live in `Data/F4ForgeNet/Config/`. Each filename follows the original plugin path and stays stable across shadow copies and reloads. File changes apply automatically. Invalid edits keep the previous values and produce a log entry.
- Dear Modding UI generates settings pages for supported plugins, including checkboxes, choices, and sliders. Added framework settings, category and page registration, updates, and cleanup when plugins unload. Settings can be saved through virtual file system overlays.
- Toggle managed DLL hot reload in **F4Forge → Development → Hot Reload** or set `PluginHotReload = true` under `[Development]` in `Data/F4SE/Plugins/F4Forge/Framework.cfg`. Restart the game to apply it. `F4FORGE_HOT_RELOAD=1` still overrides the saved value. CFG edits reload independently.
- Fixed native dependencies staying loaded after a plugin reload. The loader releases native handles it owns after plugin cleanup and managed unload.

### Save data and world transitions

- `GameSaveData` stores keyed bytes per plugin in the F4SE co-save. Read, write, remove, and list entries, enumerate saved plugin IDs, and remap saved FormIDs after load-order changes. Saved data survives a plugin's temporary absence.
- Plugin data is limited to 256 KiB per key and 16 MiB per save across plugins. Save records are checked before allocation, and the SDK reassembles large lists in chunks.
- `GameWorld`, `GetWorldReadiness`, `WaitUntilReadyAsync`, and `GameThread.RunWhenReadyAsync` coordinate work with world entry, loading screens, player placement, and form restoration.
- `WorldReadyEvent.FirstEntry` distinguishes a new world from a resumed one. Temporary loading screens pause work. A different load, a failed load, a return to the main menu, or shutdown cancels pending work for the previous world.
- Fixed world entry through `coc` from the main menu when the usual load notification is absent. A cell change triggers a fresh check of the game state.

### Runtime forms and crafting recipes

- `GameForms.CreateAsync` waits for world readiness. Create or clone miscellaneous items (`MISC`), keywords (`KYWD`), globals (`GLOB`), form lists (`FLST`), and crafting recipes (`COBJ`). Use `WithForm` to copy a source and override individual fields.
- Recipes support workbench keywords, item and component requirements, output counts, and item or object-mod outputs. Cloning a recipe with condition chains or category filters is currently unsupported.
- Choose a session-only or persistent lifetime. Stable plugin and declaration IDs prevent duplicate registrations. Conflicting definitions are rejected, and failed registrations can be retried.
- Restore persistent records in dependency order, remap file-backed references, and recover saved global values and form-list links. Missing dependencies and occupied IDs are reported without overwriting existing records. `FormsRestoredEvent` reports the number restored.
- Reconcile counts for persistent miscellaneous items held by the player and observed, resolvable containers. Only missing quantities are replenished. Counts alone cannot restore dropped references, unavailable containers, or individual stack metadata.

### Forms, files, and game data

- Page through records by type and through form lists. Inspect file indices, record origins, local and numeric IDs, registry counts, type relationships, factory metadata, default objects, and default records.
- Read record and object state, classification, components, localized names, descriptions, and subtag text. Edit shared names, local-map visibility, record flags, change masks, and automatic value calculation.
- Find keywords by plugin or editor ID, inspect inherited and typed slots, edit individual keywords, and validate batches of up to 256 distinct IDs. Manage attachment parents and form-list membership.
- Inspect and evaluate conditions on recipes, perks, and magic effects. Inspect and compare reference extra data, promote or demote references, preview temporary instances, update spline data, and refresh instance names.
- Inspect base instance data, object modifications, loose-mod matches, desirability, and favor values. Added checks for file indices, UTF-8 filename length, form ownership, and stale sessions.

### Inventory, containers, and equipment

- Read item counts, gold, adjusted weight, damage types, resistances, armor-slot overlap, and default container contents. Add or remove container entries and reset inventories.
- Page through stacks and identify an exact instance by position and fingerprint. Read its status, rename it, change its condition, lock equipment, or remove a quantity. Equip, unequip, or drop the selected stack.
- Inspect modification slots, check fit, attach or remove object mods, and create items with mods already attached. Added operations for worn items, inventory lists, handles, and stack merging.
- Fixed item renaming by using the engine's write callback. Item condition updates now reach all matching stacks. Player inventory notifications reconnect when the list is created late or the player enters a cell through the console.

### Actors, AI, and progression

- Added 70 queries and 78 commands under `Actors`. Inspect base NPCs, life state, visibility, body data, animation and controller flags, movement, heading, eye position, line of sight, collision, and nearby bones.
- Change position, movement, avoidance, appearance, and 3D state. Work with pathing, mounts, furniture, AI packages, following, fleeing, and interactions.
- Inspect levels, perks, ranks, and perk entries. Modify SPECIAL, grant experience, use skills, and apply or remove perks.
- Query factions, ownership, hostility, detection, and crime. Manage bounties, fines, trespass alarms, and prison time. Start or end dialogue and inspect speech, responses, and voice timing.
- Work with equipped items, pickup actions, consumables, combat groups, targets, cooldowns, damage, death, and resurrection.

### Player, camera, time, and game settings

- Read the player handle, difficulty, immortality, and god mode. Control first-person visibility and spectator mode.
- Query camera state, position, translation, rotation, and the world camera. Control FOV, camera roots, free camera, furniture and Pip-Boy modes, state transitions and the state stack. Added state callbacks, third-person look input, rotation, and drawn-state updates.
- `GameSettings` reads GMST, INI, and preference values, including effective INI lookup. Add, update, remove, and synchronize settings, or validate a batch of floating-point updates before applying it.
- Read the AI timer, elapsed game hours, calendar month, and current and target time multipliers. Apply multiplier changes immediately or gradually.
- Inspect data loading, readiness, and game update flags. Dispatch player positioning phases. Query award status and explicitly request award and provider operations. Results depend on the active provider.

### Menus, trading, and events

- `GameMenus` lists registered menus, reads menu snapshots and open state, registers menus, checks custom renderer output, refreshes the cursor, and updates controller mode.
- `GameBarterMenu` exposes the active vendor and inventory, list entries, prices, caps owed, and displayed trade values. Plugins can transfer items, confirm investments, complete or clear trades, handle messages and input, and refresh lists, caps, and encumbrance.
- Merchant top-ups now update the active trade, including its temporary inventory. `PopulateMenuObj` returns serializer-independent `DataValue` entries.
- Added 12 public events for inventory and container changes, equipment, crafting, modification, object loading, menus, tutorials, form restoration, and world transitions. `InventoryChangedEvent` follows the player. `ContainerChangedEvent` reports movement between owners.

### Runtime, transport, and architecture

- Native modules share game-thread identification and dispatch through the verified game message pump. Pending work is isolated across framework restarts. Inventory callbacks, player cell subscriptions, UI callbacks, and Papyrus completion now use the shared thread checks or dispatcher.
- Component startup initializes dispatch infrastructure, then native modules, event sources, and SDK loaders. Shared route ownership handles cleanup and startup rollback. Player and actor-value routes moved to their owning modules while keeping their existing channel names.
- Form types register their own creation, persistence, dependency, and inventory rules. Added native helpers for scoped file reads, serialization callbacks, record and component lifetimes, draft ownership, factory rollback, private extra-data lists, and temporary instance lifetimes.
- Replaced fixed string calls across SDK subsystems with typed queries and commands. Shared operation bases handle repeated validation. Configuration uses the host's channels and serializer. Papyrus callbacks and barter results no longer expose JSON-specific values.
- Raised the shared message limit from 1 MiB to 256 MiB, including the serialized envelope. Intercepted console commands retain a separate 1 MiB limit.
- Added orderly component shutdown before engine teardown on Fallout 4 **1.11.240**. The exit hook checks the runtime and call site before installation.

### Examples, tools, tests, and documentation

- **RichMerchants** adds only the caps missing from the current vendor's configured minimum when barter opens. **LegendaryEnchantment** registers a persistent Legendary Chip once per world and logs how to obtain it. Both examples are separate from the framework download.
- Added the `f4forge-plugin` C# template. Its archive script and both examples package a single plugin DLL under `Data/F4ForgeNet/` and check for extra runtime dependencies.
- Added `F4Forge.Testing`, the `F4Forge.GameTests` plugin, and a runner for direct or Mod Organizer 2 deployment. It supports filtering, attaching to a running game, recovery after crashes or timeouts, and coverage reports.
- Expanded native module, .NET, fake-host, and in-game tests. CI checks the host, SDK, API generator, checklist, standalone modules, test runner, and game test plugin build.
- SDK publication follows a published GitHub Release. Template publication checks for changes since the previous published release. Shared release validation reads the SDK version, checks the tag and main branch, and removes the fixed minimum version from CI.
- Added VS Code project settings and expanded the development guides. The CommonLibF4 checklist now has a flatter layout, a subsystem index, and mappings from SDK operations to native implementations. Added guides for actors, camera controls, game state, forms, and world readiness.

<details>
<summary>All 524 public SDK types added since 0.3.3</summary>

Names are grouped by subsystem. `<>` marks a generic type with one type parameter.

#### New game events

| Public contract | Channel name |
| --- | --- |
| `F4Forge.Net.Actors.Events.ActorEquipChangedEvent` | `game.actor.equip.changed` |
| `F4Forge.Net.Actors.Events.ObjectLoadedEvent` | `game.object.loaded` |
| `F4Forge.Net.Crafting.Events.ItemCraftedEvent` | `game.item.crafted` |
| `F4Forge.Net.Game.World.Events.WorldReadyEvent` | `game.world.ready` |
| `F4Forge.Net.Game.World.Events.WorldUnloadingEvent` | `game.world.unloading` |
| `F4Forge.Net.Inventory.Events.ContainerChangedEvent` | `game.container.changed` |
| `F4Forge.Net.Inventory.Events.InventoryChangedEvent` | `game.inventory.changed` |
| `F4Forge.Net.Objects.Events.FormsRestoredEvent` | `game.forms.restored` |
| `F4Forge.Net.UI.Events.ItemModdedEvent` | `game.item.modded` |
| `F4Forge.Net.UI.Events.MenuModeChangedEvent` | `game.menu.mode.changed` |
| `F4Forge.Net.UI.Events.MenuModeCounterChangedEvent` | `game.menu.mode.counter.changed` |
| `F4Forge.Net.UI.Events.TutorialEvent` | `game.ui.tutorial` |

#### F4Forge.Configuration

- **Types (10)** — `AcceptableValueBase`, `AcceptableValueList<>`, `AcceptableValueRange<>`, `ConfigDefinition`, `ConfigDescription`, `ConfigEntryBase`, `ConfigEntry<>`, `ConfigStore`, `FileConfigStore`, `SettingChangedEventArgs`

#### Actors

- **Queries (70)** — `CanActorUseIdle`, `CanInterpolateActorAnimation`, `CheckActorCast`, `CheckActorDamageModifier`, `DoActorsShareCombatGroup`, `DoesActorUseAttackPercents`, `GetActor3DUpdateFlag`, `GetActorAcrobatics`, `GetActorAimVector`, `GetActorAlpha`, `GetActorBaseNpc`, `GetActorBodyPartData`, `GetActorCannibal`, `GetActorClosestBone`, `GetActorCollisionFilter`, `GetActorCombatStyle`, `GetActorControllerFlags`, `GetActorCrimeGold`, `GetActorCrimeTrackingFaction`, `GetActorCurrentAmmo`, `GetActorCurrentCollisionGroup`, `GetActorCurrentEyeLevel`, `GetActorCurrentFireLocation`, `GetActorDesiredSpeed`, `GetActorEquippedItem`, `GetActorEyeAngles`, `GetActorEyeHeading`, `GetActorEyeVector`, `GetActorHeading`, `GetActorLastRiddenMount`, `GetActorLevel`, `GetActorLifeState`, `GetActorLineOfSightPosition`, `GetActorMobilityCrippled`, `GetActorMotionState`, `GetActorMount`, `GetActorPerkEntries`, `GetActorPerkRank`, `GetActorPowerAttackPercent`, `GetActorResponse`, `GetActorSex`, `GetActorSpeakingArchetype`, `GetActorVampireFeed`, `HasActorBeenAttacked`, `HasActorCombatGroup`, `HasActorObjects`, `HasActorPerkEntries`, `IsActorAtPoint`, `IsActorCachedOwnerInCombatantFaction`, `IsActorCachedOwnerNpc`, `IsActorCachedOwnerUndead`, `IsActorCrippled`, `IsActorFollowing`, `IsActorGhost`, `IsActorHostileTo`, `IsActorInCombat`, `IsActorInFaction`, `IsActorJumping`, `IsActorPathValid`, `IsActorPathing`, `IsActorPathingComplete`, `IsActorPowerAttackCoolingDown`, `IsActorQuadruped`, `IsActorSneaking`, `IsActorSpeakingDone`, `IsActorVisible`, `IsValidActorTarget`, `ShouldActorHandleEquipNow`, `ShouldActorPivotToFaceCamera`, `ShouldUpdateActorCharacter`
- **Commands (78)** — `AddActorPerk`, `ApplyActorPerksFromBase`, `AssignActorPackage`, `AttachActorArrow`, `CalculateActorDetection`, `CheckActorTemporaryModifiers`, `ClearActorAttackStates`, `DetachActorArrow`, `DrinkActorPotion`, `DropActorItems`, `DropItem`, `EndActorDialogue`, `EndActorInterruptPackage`, `EquipItem`, `ExitActorCover`, `ForceActorDetection`, `HandleActorHealthDamage`, `ModifyActorCrimeGold`, `ModifyActorMovementData`, `ModifyActorSpecial`, `PayActorFine`, `PerformActorAction`, `PickUpActorObject`, `PlaceActorInFurniture`, `PlaceActorOnMount`, `PlayActorPickUpSound`, `PlayActorSound`, `RaiseActorTrespassAlarm`, `ReloadActorWeapon`, `RemoveActorCrimeGold`, `RemoveActorPerk`, `ReparentActorWeapon`, `RequestActorDeath`, `ResetActor3D`, `ResetActor3DWithOptions`, `ResurrectActor`, `RewardActorExperience`, `SendActorToPrison`, `ServeActorPrisonTime`, `SetActorAlpha`, `SetActorAvoidanceDisabled`, `SetActorBeenAttacked`, `SetActorCannibal`, `SetActorCrimeGold`, `SetActorCurrentAmmo`, `SetActorCurrentAmmoCount`, `SetActorGunState`, `SetActorHandsDrawn`, `SetActorHeading`, `SetActorInDialogueWithPlayer`, `SetActorLastRiddenMount`, `SetActorLifeState`, `SetActorPosition`, `SetActorRefraction`, `SetActorSneaking`, `SetActorSpeakingDone`, `SetActorStartingPosition`, `SetActorVampireFeed`, `StartActorCannibalPackage`, `StartActorDialogue`, `StartActorDoNothingPackage`, `StartActorFlee`, `StartActorGetUpPackage`, `StartActorPowerAttackCooldown`, `StartActorVampireFeedPackage`, `StopActorCombat`, `StopActorInteraction`, `UnequipActorObject`, `UnequipItem`, `UpdateActor3DPosition`, `UpdateActorAlpha`, `UpdateActorCombatControllerSettings`, `UpdateActorControllerSimulationSettings`, `UpdateActorFadeSettings`, `UpdateActorMotionDrivenState`, `UpdateActorVoiceTimer`, `UseActorAmmo`, `UseActorSkill`
- **Types (21)** — `Actor3DUpdateFlag`, `ActorAvoidanceResult`, `ActorBone`, `ActorCastResult`, `ActorCollisionFilter`, `ActorDeathStatus`, `ActorDetection`, `ActorEquippedItem`, `ActorEyeAngles`, `ActorEyeVector`, `ActorGunState`, `ActorLifeState`, `ActorLineOfSightLocation`, `ActorMotionState`, `ActorMovementDelta`, `ActorObjectMatch`, `ActorPerkEntry`, `ActorSex`, `ActorSoundStatus`, `PackageObjectType`, `PerkEntryPoint`

#### Console

- **Commands (1)** — `ExecuteConsoleCommand`

#### Diagnostics

- **Queries (1)** — `IsNativePluginLoaded`

#### Game.Awards

- **Queries (1)** — `IsUltimateAwardEarned`
- **Commands (5)** — `ClearAward`, `DestroyAwardSystem`, `InitializeAwardSystem`, `RegisterAwardSystem`, `UnlockAward`
- **Types (1)** — `GameAwards`

#### Game.Settings

- **Queries (1)** — `GetSetting`
- **Commands (5)** — `AddSetting`, `RemoveSetting`, `SetSetting`, `SetSettingFloats`, `SynchronizeSettings`
- **Types (8)** — `FloatSettingUpdate`, `GameSettings`, `SettingCollection`, `SettingColor`, `SettingFileOperation`, `SettingKind`, `SettingSnapshot`, `SettingValue`

#### Game.State

- **Queries (3)** — `IsGameDataLoaded`, `IsGameDataReady`, `ShouldGameSystemsUpdate`
- **Commands (1)** — `ProcessPlayerPosition`
- **Types (3)** — `EventNotifyControl`, `GameState`, `PlayerPositionPhase`

#### Game.Time

- **Queries (5)** — `GetAiTimer`, `GetGlobalTimeMultiplier`, `GetGlobalTimeMultiplierTarget`, `GetHoursPassed`, `GetMonth`
- **Commands (1)** — `SetGlobalTimeMultiplier`
- **Types (1)** — `GameTime`

#### Game.World

- **Queries (1)** — `GetWorldReadiness`
- **Types (2)** — `GameWorld`, `WorldReadiness`

#### Input

- **Queries (2)** — `GetControllerState`, `GetInputState`

#### Inventory

- **Queries (18)** — `CanAttachObjectMod`, `DoArmorSlotsOverlap`, `FindInventoryHandle`, `GetAdjustedItemWeight`, `GetContainerEntries`, `GetGoldAmount`, `GetInventoryHandleItem`, `GetInventoryItem`, `GetInventoryItemStacks`, `GetInventoryItemTotals`, `GetInventoryItems`, `GetInventoryListEntry`, `GetInventoryStackStatus`, `GetItemCount`, `GetItemDamageTypes`, `GetItemResistances`, `GetWeightInContainer`, `HasContainer`
- **Commands (26)** — `AddContainerEntries`, `AddContainerEntry`, `AddInventoryItem`, `AddInventoryListItem`, `AddItem`, `AddWornItem`, `AttachObjectMod`, `ClearInventoryList`, `CreateInventoryList`, `DestroyInventoryList`, `FillInventoryList`, `MergeInventoryHandleStacks`, `MergeInventoryStacks`, `RemoveAllWornObjects`, `RemoveContainerEntry`, `RemoveInventoryItem`, `RemoveInventoryListItem`, `RemoveInventoryListStack`, `RemoveObjectMod`, `ResetInventory`, `SendContainerChanged`, `SetInventoryItemHealth`, `SetItemDisplayName`, `SetItemEquipLocked`, `SetItemHealth`, `SetStackEquipLocked`
- **Types (15)** — `AdjustedItemWeight`, `ContainerEntry`, `InventoryHandleItem`, `InventoryItemInstance`, `InventoryItemPage`, `InventoryItemSnapshot`, `InventoryItemTotals`, `InventoryListEntry`, `InventoryStackStatus`, `ItemTypeValue`, `NewContainerEntry`, `ObjectModAttachCheck`, `ObjectModAttachment`, `ObjectModChange`, `ObjectModSlot`
- **Event types (1)** — `InventoryChangeType`

#### Objects

- **Queries (55)** — `CalculateObjectFavor`, `CheckFormConditions`, `CompareForms`, `CompareReferenceExtra`, `CompareReferenceExtras`, `DescribeObjectMod`, `FormByNumericId<>`, `FormListContains`, `FormsByType<>`, `GetBaseInstanceData`, `GetCollectedKeywords`, `GetConstructibleObject`, `GetDefaultKeyword`, `GetDefaultObjectSlot`, `GetDefaultObject<>`, `GetDefaultRecord`, `GetFormClassification`, `GetFormComponents`, `GetFormConditions`, `GetFormDescription`, `GetFormDesirability`, `GetFormDetails`, `GetFormDiagnostics`, `GetFormFactory`, `GetFormListEntries<>`, `GetFormListIndex`, `GetFormNumericId`, `GetFormRegistryCounts`, `GetFormSource`, `GetFormState`, `GetFormSubTagText`, `GetFormText`, `GetFormTypes`, `GetGameFile`, `GetGameFileIndices`, `GetGlobalValue`, `GetKeywordIndex`, `GetKeywordSlots`, `GetKeywords`, `GetLoadedGameFile`, `GetObjectModsForLooseMod`, `GetObjectState`, `GetReferenceExtraData`, `GetTypedKeywordIndex`, `HasAttachParent`, `HasKeyword`, `HasKeywordText`, `HasReferenceExtraData`, `IsChildFormType`, `IsFormIdInUse`, `IsGamePluginActive`, `KeywordByEditorId`, `KeywordByPlugin`, `MatchesFormTypes`, `ResolveDefaultObject<>`
- **Commands (20)** — `AddAttachParent`, `AddFormChange`, `AddFormKeywords`, `AddFormListEntry`, `CheckModsLoaded`, `DemoteReference`, `PreviewObjectInstance`, `PromoteReference`, `RefreshReferenceInstanceName`, `RemoveFormChange`, `RemoveFormKeywords`, `ReplaceFormKeywords`, `SetFormAltered`, `SetFormFullName`, `SetFormInGameFlags`, `SetFormKeyword`, `SetFormOnLocalMap`, `SetGlobalValue`, `SetObjectAutoCalc`, `SetReferenceSpline`
- **Definitions (8)** — `ConstructibleObjectDefinition`, `FormDefinition`, `FormDefinition<>`, `FormListDefinition`, `GlobalDefinition`, `KeywordDefinition`, `MiscItemDefinition`, `RecipeIngredient`
- **Types (47)** — `ActorAction`, `ActorPackage`, `Ammo`, `BaseInstanceData`, `BodyPartData`, `Cell`, `CombatStyle`, `ConstructibleObject`, `ConstructibleObjectSnapshot`, `DefaultObjectSlot`, `Direction`, `ExtraComparison`, `Faction`, `FormClassification`, `FormComponents`, `FormCondition`, `FormCreationBuilder<>`, `FormDiagnostics`, `FormFactoryInfo`, `FormLifetime`, `FormList`, `FormNumericId`, `FormPageExtensions`, `FormPage<>`, `FormRegistryCounts`, `FormSnapshotPage`, `FormSource`, `FormState`, `FormText`, `FormTypeInfo`, `GameFile`, `GameFileIndices`, `GameForms`, `Global`, `IFormPageQuery<>`, `Idle`, `Keyword`, `KeywordSlots`, `MagicItem`, `MiscItem`, `Npc`, `ObjectMod`, `ObjectModSnapshot`, `ObjectState`, `Perk`, `RecipeIngredientSnapshot`, `ReferenceExtraData`
- **Query helpers (1)** — `FormPaging`

#### Operations

- **Types (11)** — `ActorItemOperation`, `ActorOperation`, `ActorQuery<>`, `ActorSlotQuery<>`, `EquippedItemOperation`, `FormPairOperation`, `InventoryItemInstanceOperation`, `InventoryItemModOperation`, `InventoryItemOperation`, `InventoryOwnerOperation`, `KeywordBatchOperation`

#### Papyrus

- **Commands (1)** — `SendPapyrusEvent`

#### Player.Camera

- **Queries (8)** — `GetCameraPosition`, `GetCameraRotation`, `GetCameraState`, `GetCameraTranslation`, `GetCurrentCameraState`, `GetFreeRotationMode`, `GetWorldRootCamera`, `IsCameraState`
- **Commands (18)** — `BeginCameraState`, `EndCameraState`, `HandleCameraLookInput`, `PopCameraState`, `ProcessCameraWeaponDrawnChange`, `PushCameraState`, `SetCameraEnabled`, `SetCameraFov`, `SetCameraRoot`, `SetCameraState`, `SetFreeRotationMode`, `StartFurnitureMode`, `StartPipboyMode`, `StopPipboyMode`, `ToggleFreeCameraMode`, `UpdateCamera`, `UpdateCameraRotation`, `UpdateCameraState`
- **Types (5)** — `CameraRotation`, `CameraState`, `CameraStateSnapshot`, `GameCamera`, `WorldCameraSnapshot`

#### Player

- **Queries (4)** — `GetPlayerDifficulty`, `GetPlayerHandle`, `IsPlayerImmortal`, `IsPlayerInGodMode`
- **Commands (2)** — `InitiateSpectator`, `ShowFirstPerson`
- **Types (2)** — `DifficultyLevel`, `GamePlayer`

#### Resources

- **Queries (1)** — `ReadResource`

#### Saves

- **Queries (4)** — `GetSaveData`, `ListSaveDataKeys`, `ListSaveDataPlugins`, `ResolveSavedFormId`
- **Commands (2)** — `RemoveSaveData`, `SetSaveData`
- **Types (2)** — `GameSaveData`, `SaveDataLimits`

#### Serialization

- **Types (1)** — `DataValue`

#### Threading

- **Types (1)** — `WorldThreadExtensions`

#### UI

- **Queries (12)** — `CustomRendererHasQuads`, `GetActiveBarterVendor`, `GetCapsOwedByPlayer`, `GetDisplayBarterValues`, `GetInventoryItemByListIndex`, `GetItemValue`, `GetMenu`, `GetRegisteredMenus`, `IsMenuOpen`, `IsPrismaAvailable`, `IsUiAvailable`, `ReadMovieVariable<>`
- **Commands (17)** — `AddBarterVendorCaps`, `ClearTradingData`, `CompleteTrade`, `ConfirmInvestment`, `DoItemTransfer`, `InvokeMovieAction`, `InvokeMovieFunction<>`, `OnButtonEventRelease`, `PopulateMenuObj`, `ProcessMessage`, `RefreshCursor`, `RegisterMenu`, `SetMenuSuppressed`, `UpdateControllerType`, `UpdateEncumbranceAndCaps`, `UpdateList`, `WriteMovieVariable`
- **Types (9)** — `BarterInventoryEntry`, `BarterMessageResult`, `BarterMessageType`, `BarterVendor`, `BarterVendorCapsChange`, `GameBarterMenu`, `GameMenus`, `IMenuName`, `MenuSnapshot`

</details>

<details>
<summary>Implementation history by topic</summary>

| Change | Commits |
| --- | --- |
| Native host and SDK checks in CI | [`bfe141a`](https://github.com/evgeniy-kryazhev/F4Forge/commit/bfe141a) |
| Configuration, file storage, framework and plugin settings in Dear Modding UI | [`8c9c6dc`](https://github.com/evgeniy-kryazhev/F4Forge/commit/8c9c6dc) [`5814c45`](https://github.com/evgeniy-kryazhev/F4Forge/commit/5814c45) [`8db2e44`](https://github.com/evgeniy-kryazhev/F4Forge/commit/8db2e44) [`8f9701b`](https://github.com/evgeniy-kryazhev/F4Forge/commit/8f9701b) |
| Shared dispatch, RichMerchants, inventory support, native dependency cleanup, and merge of PR #12 | [`742128e`](https://github.com/evgeniy-kryazhev/F4Forge/commit/742128e) [`3f24391`](https://github.com/evgeniy-kryazhev/F4Forge/commit/3f24391) [`738dc69`](https://github.com/evgeniy-kryazhev/F4Forge/commit/738dc69) [`e50199c`](https://github.com/evgeniy-kryazhev/F4Forge/commit/e50199c) |
| Game settings, release automation, editor setup, and the C# template | [`10835be`](https://github.com/evgeniy-kryazhev/F4Forge/commit/10835be) [`14f5ccf`](https://github.com/evgeniy-kryazhev/F4Forge/commit/14f5ccf) [`902c1cd`](https://github.com/evgeniy-kryazhev/F4Forge/commit/902c1cd) |
| Menus, barter operations, and active vendor balance updates | [`243e11f`](https://github.com/evgeniy-kryazhev/F4Forge/commit/243e11f) [`2becf35`](https://github.com/evgeniy-kryazhev/F4Forge/commit/2becf35) [`4717a08`](https://github.com/evgeniy-kryazhev/F4Forge/commit/4717a08) |
| Form enumeration, stack identity, item modifications, actor equipment, and notifications | [`15b0d92`](https://github.com/evgeniy-kryazhev/F4Forge/commit/15b0d92) [`e28ee93`](https://github.com/evgeniy-kryazhev/F4Forge/commit/e28ee93) [`f4b7e3d`](https://github.com/evgeniy-kryazhev/F4Forge/commit/f4b7e3d) [`8cf0842`](https://github.com/evgeniy-kryazhev/F4Forge/commit/8cf0842) [`09e0ff0`](https://github.com/evgeniy-kryazhev/F4Forge/commit/09e0ff0) [`b8c032f`](https://github.com/evgeniy-kryazhev/F4Forge/commit/b8c032f) |
| Co-save data, inventory subscriptions, game tests, renaming, container operations, and shutdown | [`23e69a0`](https://github.com/evgeniy-kryazhev/F4Forge/commit/23e69a0) [`01565e6`](https://github.com/evgeniy-kryazhev/F4Forge/commit/01565e6) [`0bdcfc5`](https://github.com/evgeniy-kryazhev/F4Forge/commit/0bdcfc5) [`836c24c`](https://github.com/evgeniy-kryazhev/F4Forge/commit/836c24c) [`ef4b832`](https://github.com/evgeniy-kryazhev/F4Forge/commit/ef4b832) [`9e3c7cf`](https://github.com/evgeniy-kryazhev/F4Forge/commit/9e3c7cf) |
| Actor API and subsystem checklist | [`b37b358`](https://github.com/evgeniy-kryazhev/F4Forge/commit/b37b358) [`4f55321`](https://github.com/evgeniy-kryazhev/F4Forge/commit/4f55321) |
| Time, calendar, game state, player placement, and awards | [`b821e03`](https://github.com/evgeniy-kryazhev/F4Forge/commit/b821e03) [`c9bd93a`](https://github.com/evgeniy-kryazhev/F4Forge/commit/c9bd93a) [`7a34389`](https://github.com/evgeniy-kryazhev/F4Forge/commit/7a34389) [`b5be910`](https://github.com/evgeniy-kryazhev/F4Forge/commit/b5be910) |
| Player status, camera controls, callbacks, and documentation | [`cf954e2`](https://github.com/evgeniy-kryazhev/F4Forge/commit/cf954e2) [`56052ea`](https://github.com/evgeniy-kryazhev/F4Forge/commit/56052ea) [`c5655f8`](https://github.com/evgeniy-kryazhev/F4Forge/commit/c5655f8) [`a5ad79d`](https://github.com/evgeniy-kryazhev/F4Forge/commit/a5ad79d) |
| Record state, file origins, localized text, keywords, defaults, and reference extras | [`8ed5986`](https://github.com/evgeniy-kryazhev/F4Forge/commit/8ed5986) [`cb73e0d`](https://github.com/evgeniy-kryazhev/F4Forge/commit/cb73e0d) [`4499933`](https://github.com/evgeniy-kryazhev/F4Forge/commit/4499933) [`4cec825`](https://github.com/evgeniy-kryazhev/F4Forge/commit/4cec825) [`2df19cb`](https://github.com/evgeniy-kryazhev/F4Forge/commit/2df19cb) [`583628a`](https://github.com/evgeniy-kryazhev/F4Forge/commit/583628a) [`ec63d0e`](https://github.com/evgeniy-kryazhev/F4Forge/commit/ec63d0e) |
| Conditions, persistence, registries, index validation, parameter names, and API mapping | [`6059e59`](https://github.com/evgeniy-kryazhev/F4Forge/commit/6059e59) [`2fbd222`](https://github.com/evgeniy-kryazhev/F4Forge/commit/2fbd222) [`c029e7c`](https://github.com/evgeniy-kryazhev/F4Forge/commit/c029e7c) [`5f81710`](https://github.com/evgeniy-kryazhev/F4Forge/commit/5f81710) [`13357bd`](https://github.com/evgeniy-kryazhev/F4Forge/commit/13357bd) [`fed4fe3`](https://github.com/evgeniy-kryazhev/F4Forge/commit/fed4fe3) |
| Live type checks, keyword batches, change tracking, and bound objects | [`c7ffe3f`](https://github.com/evgeniy-kryazhev/F4Forge/commit/c7ffe3f) [`9148e08`](https://github.com/evgeniy-kryazhev/F4Forge/commit/9148e08) [`56315d6`](https://github.com/evgeniy-kryazhev/F4Forge/commit/56315d6) |
| Native archives, record lifetimes, factories, extra data, temporary instances, splines, and coverage review | [`e409644`](https://github.com/evgeniy-kryazhev/F4Forge/commit/e409644) [`ceef5ee`](https://github.com/evgeniy-kryazhev/F4Forge/commit/ceef5ee) [`6d6da3e`](https://github.com/evgeniy-kryazhev/F4Forge/commit/6d6da3e) [`5e012af`](https://github.com/evgeniy-kryazhev/F4Forge/commit/5e012af) [`f78be29`](https://github.com/evgeniy-kryazhev/F4Forge/commit/f78be29) [`617e4e8`](https://github.com/evgeniy-kryazhev/F4Forge/commit/617e4e8) [`de35c91`](https://github.com/evgeniy-kryazhev/F4Forge/commit/de35c91) [`52f1299`](https://github.com/evgeniy-kryazhev/F4Forge/commit/52f1299) |
| Form creation, cloning, co-save restoration, and crafting recipes | [`559bda6`](https://github.com/evgeniy-kryazhev/F4Forge/commit/559bda6) |
| LegendaryEnchantment and single-DLL example archives | [`773fa35`](https://github.com/evgeniy-kryazhev/F4Forge/commit/773fa35) |
| World readiness and stale-work cancellation | [`9da3201`](https://github.com/evgeniy-kryazhev/F4Forge/commit/9da3201) |
| Route ownership, startup order, SDK contracts, serializers, and lookup fixes | [`74f17c5`](https://github.com/evgeniy-kryazhev/F4Forge/commit/74f17c5) |

</details>

[Compare v0.3.3 and v0.3.4](https://github.com/evgeniy-kryazhev/F4Forge/compare/v0.3.3...v0.3.4)
