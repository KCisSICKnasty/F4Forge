# Forms and game data

The [subsystem snapshot](api-by-subsystem.md#forms-and-game-data) at `a5ad79d`
lists 263 declarations, including overloads. Nine are marked. Use [api.md](api.md)
as the implementation record. Keep runtime verification separate from compilation
and transport tests. The counts below assign every declaration to one owner.

## Delivery order

| Step | Declaration owners | Count | Deliverable and verification |
| --- | --- | ---: | --- |
| 1 | TESForm, TESObject, TESBoundObject, std formatter and to_string | 109 | Audit lookup and enumeration. Read flags, type, capabilities and object state. Check player base versus player reference, missing objects and expired sessions. Separate mutation from observation. |
| 2 | TESDataHandler, TESFile | 31 | Resolve plugin names and regular or light indices. Report source files and local IDs. Test index zero, missing files, dynamic forms and the two index limits. |
| 3 | TESFullName, TESDescription | 9 | Copy localized text and lengths during the call. Distinguish a missing component from empty text. Exercise Unicode and name changes on disposable data. |
| 4 | BGSListForm, BGSKeyword, BGSKeywordForm, BGSTypedKeywordValueArray, both detail helpers, IKeywordFormBase, TESObjectREFR | 35 | Add list indices, keyword slots, search, typed lookups and explicit edits. Test duplicate adds, invalid keyword types, null slots, reference versus base and cross-session pairs. |
| 5 | BGSDefaultObject, BGSDefaultObjectManager, DEFAULT_OBJECT_DATA, IFormFactory, ConcreteFormFactory, DefaultObjectFormFactory | 24 | Read slots, resolved defaults and factory descriptors. Verify empty slots, bounds, type mismatches and missing factories. Gate creation on ownership and rollback. |
| 6 | BaseExtraList, BSExtraData, ExtraDataList, ExtraTextDisplayData | 22 | Resolve extra data through a live owner. Test presence, missing data, display names and stale owners. Require typed payloads and destruction rules before copying or removing entries. |
| 7 | TESCondition, TESConditionItem | 8 | Bind conditions to an owning record and evaluate with explicit subject and target. Test empty lists, invalid indices, comparisons and missing targets. Isolate destructive clearing. |
| 8 | BaseFormComponent, BGSCreatedObjectManager, BGSDynamicPersistenceManager, BGSNumericIDIndex, BGSPreloadable, BGSPreviewTransform | 25 | Inspect components and numeric IDs. Verify ownership, promotion and demotion, and engine phases for loading, copying and reference management. |
| | **Total** | **263** | |

## Implementation and checks

1. Add independent native components under `native/src/modules/forms/` and
   [typed operations](operations.md) under `F4Forge.Net/Objects/`. Reuse
   `RouteSet`, `World().Require`, `WithForm` and the plugin-scoped message channel.
   Revalidate each related form and copy results before releasing native owners.
2. For each step build the plugin and exercise the SDK contract. Add in-game tests
   for engine behavior that the standalone transport cannot verify. Run the shared
   native suites, managed tests and checklist self-test before handoff.
3. Keep each tested slice in a focused commit. Mark only implemented signatures.
   Record unverified runtime assumptions and the exact prerequisites for open work.

## Delivery status

The [operation index](forms-and-game-data.md) maps 44 new queries and 19 new
commands to their native routes. The checklist covers all 263 declarations.
This includes existing calls, native helpers and overloads used by a single
operation. Of the 119 declarations added after the first 144, 48 are covered
by SDK routes and their helpers. The other 71 are grouped under native APIs
for archives (21), lifecycle and condition contexts (27), factories and draft
records (17), and extra data ownership (6). See the
[native entry points](forms-and-game-data.md#native-operations-that-require-engine-context)
for caller responsibilities.

The following integration checks still require Fallout 4.

| Step | Marked | Open | In-game verification |
| --- | ---: | ---: | --- |
| 1 | 109 | 0 | Compare live signatures and flags, then check tracking masks and instance overrides after reloading an isolated save. |
| 2 | 31 | 0 | Compare regular and light indices with the active load order. Traverse a private file and check group and chunk boundaries in engine callbacks. |
| 3 | 9 | 0 | Check localized names, sparse names and copied descriptions before and after reload. |
| 4 | 35 | 0 | Check batch edits and attachment group membership on disposable records. |
| 5 | 24 | 0 | Compare DFOB records with manager slots. Check draft creation, registration and rollback under the owning engine allocator. |
| 6 | 22 | 0 | Compare two distinct owners, edit a spline and refresh an instance name. Check list copies and non-tail removal on a private list. |
| 7 | 8 | 0 | Supply a real condition context, then clear a separately owned condition list. |
| 8 | 25 | 0 | Balance created-object references across transitions and check model preloading with an engine-owned request. |
| **Total** | **263** | **0** | |
