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

The [operation index](forms-and-game-data.md) maps the 36 added SDK operations
to their native routes. The checklist now has 144 marked declarations and 119
open declarations. In-game verification remains pending for all eight steps.

| Step | Marked | Open | Next work and acceptance criteria |
| --- | ---: | ---: | --- |
| 1 | 60 | 49 | Cover remaining predicates, comparisons, type formatting and object-specific queries. Exercise type mismatches, instance overrides and empty registries. Isolate change tracking and record lifecycle callbacks. |
| 2 | 18 | 13 | Test typed lookup and array overloads against the current signature-based enumeration. Verify mod history semantics. Require a private cursor for file traversal and a rollback path for registration. |
| 3 | 5 | 4 | Establish sparse map locking and valid phases for description component initialization, copying and clearing. Test fallback names and localized text after reload. |
| 4 | 24 | 11 | Validate complete keyword batches before edits. Test empty arrays, duplicates and attach-point group indices. Confirm component copy and reset ownership. |
| 5 | 11 | 13 | Compare the DFOB singleton with manager slots. Exercise typed defaults and concrete factory overrides. Track creation through registration and failed allocation. |
| 6 | 11 | 11 | Define typed payloads and comparison qualifiers. Verify list copy, removal, destruction and spline and instance-name updates with two distinct owners. |
| 7 | 6 | 2 | Verify the parameter-struct overload with a real quest or package scope. Demonstrate ownership of a disposable list before clearing it. |
| 8 | 9 | 16 | Validate created-object reference balancing across transitions. Exercise preview component lifecycle and model queue callbacks with an engine-owned request. |
| **Total** | **144** | **119** | |

## Engine integration dependencies

- Steps 1 and 2 include load, save, revert, group and chunk callbacks. Their
  buffers and file cursors belong to the active engine operation. Establish
  callback lifetime and file ownership before exposing a scoped operation.
  Reassigning IDs also requires index updates and invalidation of existing wrappers.
- Steps 3 through 5 distinguish edits to a shared record from changes to an
  instance. Confirm persistence and rollback on an isolated save. Factories need
  an owner for an unregistered object and a cleanup path after failed registration.
- Steps 6 through 8 require live owning records. Do not send native addresses,
  unmanaged reference counts as ownership tokens, or engine task pointers to plugins.
  Verify object lifetime across unload and save transitions before enabling edits.
