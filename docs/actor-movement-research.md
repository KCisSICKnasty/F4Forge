# Actor update research for Fallout 4 1.11.240

This [stage 8](actor-api-plan.md#8-movement-physics-and-engine-updates) investigation covers the 18 open methods after the first [movement delivery](actor-movement.md). It records static evidence. No game session, plugin deployment or in-game verification was performed. The API checklist remains unchanged.

## Decisions for the next delivery

| Priority | Methods | Proposed SDK boundary |
| --- | --- | --- |
| 1 | `UpdateNoAI` | Test an NPC-only scene refresh using the actual virtual. Compare with the existing `UpdateActor3DPosition` operation. Both reach the same method on this build. |
| 1 | `ResetHavokPhysics` | Validate the existing queued 3D reset path with a constrained flag mask and a later controller check. |
| 1 | `PrecacheData` | Investigate an explicit cache warm-up for an active NPC. Confirm a valid execution phase and measure repeat calls before exposing it. |
| 2 | Movement, feedback, tracking and update methods | Instrument the owning engine calls first. A change request should affect one matching call and preserve the original timing. |
| 2 | Collision, paths and animation changes | Keep the original message or transition inside its callback. Copy values for SDK use. |
| 3 | Mover lifecycle, controller creation and ragdoll recovery | Keep ownership with the engine. Establish a real initialization, teardown or recovery transition before permitting requests. |

An event that reports an engine call is useful for verification. It does not by itself implement the corresponding method.

## Build and evidence

- Fallout 4 x64 1.11.240, executable SHA-256 `fdcef37ac1230af6d0b0050eb2142b139ef3a867b37b9211fb6edfcc646072f8`.
- Address Library `version-1-11-240-0.bin`, SHA-256 `65985cc2259384a13cffb538d74776e422e62b0cd3766485a000620242b72b06`.
- [CommonLibF4](../native/lib/commonlibf4/include/RE/A/Actor.h) revision `16cff6870d92d0018e25c971a7bbd42d91f97871`.
- The map uses decimal Address Library IDs and hexadecimal relative virtual addresses (RVAs). The primary vtable IDs are 1455516 for Actor and 1400465 for PlayerCharacter. For a virtual, read the pointer at the table plus eight times the hexadecimal slot and subtract the image base. For a direct method, use [IDs.h](../native/lib/commonlibf4/include/RE/IDs.h).
- The call sites below were checked against the executable disassembly and the receiving object's fields. A matching slot offset alone does not identify the class. Static inspection cannot establish actual thread affinity, execution frequency, mod overrides or lifetime across a live update.

| Method | Slot | Actor ID / RVA | Player ID / RVA |
| --- | --- | --- | --- |
| `Update` | `CF` | 2229751 / `C648A0` | 2232920 / `D58F50` |
| `UpdateNoAI` | `D0` | 2229752 / `C66150` | same |
| `UpdateNonRenderSafe` | `D4` | 2229768 / `C67670` | same |
| `UpdateCombat` | `FF` | 2231082 / `CD0310` | 2718666 / `D9F7A0` |
| `UpdateSprinting` | direct | 2230498 / `CB1550` | same |
| `ProcessTracking` | `12D` | 2230488 / `CAFE10` | same |
| `Move` | direct | 2229934 / `C76FE0` | same |
| `ComputeMotionFeedbackSpeedAndDirection` | `128` | 2230465 / `CAB7C0` | 2233273 / `D7EC10` |
| `UpdateFeedbackGraphSpeedAndDirection` | `129` | 2230466 / `CAB7F0` | same |
| `ResetHavokPhysics` | `121` | 2230436 / `CA7900` | 2232932 / `D5B640` |
| `PotentiallyFixRagdollState` | `D3` | 2229762 / `C670F0` | 2718660 / `D92270` |
| `CreateActorMover` | `12E` | 2230491 / `CB0E20` | same |
| `DestroyActorMover` | `12F` | 2230492 / `CB0EB0` | same |
| `CreateMovementController` | `114` | 2230235 / `C9AB30` | 2233237 / `D79440` |
| `ShouldRespondToActorCollision` | `130` | 2230494 / `CB1190` | 2233878 / `D9B630` |
| `ValidateNewPath` | `132` | 2718283 / `CB3550` | 2233290 / `D80050` |
| `HandleDefaultAnimationSwitch` | direct | 2229780 / `C68680` | same |
| `PrecacheData` | `12B` | 2230480 / `CAE700` | same |

## Frame updates

### Update and UpdateNoAI

The dispatcher contains distinct calls at `DB284E` (slot CF), `DB2887` and `DB28A6` (slot D0). Some paths pass zero in XMM1. The player override also calls the base Update at `D597C1` and `D59C2E` on separate paths. The base method reaches UpdateSprinting at `C64A3B` and reads frame time independently at `C64C28`. Supplying zero delta does not guarantee a harmless call.

Both UpdateNoAI entries load the actual vtable and jump straight to slot 12A, UpdateActor3DPosition. The wrapper never consumes its delta. NPCs reach `CAB850`, players reach `D7C430`. The player method is a separate implementation. An NPC test should invoke just one of the two entry points per sample and compare the root translation to the reference on an attached cell. Preserve the delta parameter if exposing the original signature. Do not describe it as a second AI simulation mode.

### UpdateNonRenderSafe

At `DB423A` the caller supplies frame time from `339F430`. The method can run process 3D work at `C676A2`. Another branch reads the high process elevator fade timer through `D0B450`, subtracts the global frame time at `C676F6` and writes it through `D0B470`. That timer is at high process offset 230. A second invocation could advance an unrelated fade or consume queued 3D work. Identify the engine phase and thread before adding an adapter.

### UpdateCombat and UpdateSprinting

The caller at `ED4CC2` resolves a handle, dispatches UpdateCombat, then releases the reference. The NPC implementation reads the combat controller at actor offset 328. One branch calls InitiateGetUpPackage at `CD046E`. Another can submit work at `CD04B2`. The stock player implementation immediately returns. Test against an active NPC, combat exit and controller replacement. Do not infer a successful change from a void return.

UpdateSprinting uses frame time at `CB16CD` and `CB173D`. Its cost path handles action points and power armor battery, calls ModActorValue with the damage modifier at `CB1777` and reads back the selected value at `CB1785`. It can also change sprint state. A test needs a baseline and the same number of engine frames with instrumentation enabled. Verify a single resource charge during ordinary sprinting and in power armor.

### ProcessTracking

[UpdateAnimation](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h) at `C67750` passes a null 3D argument at `C678DE`. The player Update passes a node from Get3D(false) at `D59F1B` or null at `D59F96`. ProcessTracking uses the actor's race and AI process, subtracts delta and stores updateTargetTimer at `CAFF46`. Null is a real engine input. Preserve the engine's selection and never store the node for a later frame. Check tracking changes with both paths and a scene reload.

## Movement and animation feedback

### Move

Both classes share [ApplyMovementDelta](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h) at `CAB070`, slot AD. At `CAB26C` it calls Move with the engine time step, movement vector and defer set to true. Other callers at `C675C5` and `DA1C5C` pass false. Move obtains the current character controller at `C77027`, can resolve it again at `C7713D`, updates controller flags and returns a pointer on the path through `C77D6B`.

A future request should modify the original delta once for a matching actor and session. Preserve the engine's defer choice. Copy controller availability and observed displacement separately. A pointer result cannot prove a displacement. Check zero movement, obstruction, controller replacement and a pending request across a world change.

### ComputeMotionFeedbackSpeedAndDirection and UpdateFeedbackGraphSpeedAndDirection

The same ApplyMovementDelta body supplies the previous speed and direction, transformed desired delta, actual world displacement and heading. See [ActorMotionFeedbackData](../native/lib/commonlibf4/include/RE/A/ActorMotionFeedbackData.h). The caller performs the following steps.

1. Zero eight bytes at `CAB42B` and pass that buffer to slot 128 at `CAB436`. Delta is in XMM2 and the result reference in R9.
2. Branch past the graph update on false at `CAB43E`.
3. Pass the same buffer to slot 129 at `CAB44A` only on success.

The actor and player entry points use distinct enable flags and share the helper at `D0D6C0`. The helper requires a high process and a positive time step. It can increment or reset motionFeedbackTimer at high process offset 170 (`D0D8EE`, `D0D930`). **A zero horizontal actual delta can return true without writing either output** at `D0D752`. Preserve the caller's zero initialization. A false result and a successful pair of zeros are distinct.

The observed payload is two floats at offsets 0 and 4. The graph method writes desiredSpeed at middle-high offset 428 and rotation.z at offset C0 through `D35520` and `D355C0`. Its boolean reflects process presence. Both setters can skip writes when middle-high data is absent. The two observed fields do not establish a portable C++ type definition.

Keep computation and graph application in the original movement step. Test disabled feedback, zero horizontal motion, normal motion, missing middle-high data and graph writeback. Verify that the timer advances at most once for each original computation.

## Physics and ownership

### ResetHavokPhysics

The base method saves fallStartHeight, pitchAngle and rollAngle from the old controller. It calls DetachHavok at `CA795E` and InitHavok at `CA7972`, reacquires the controller at `CA79A5` and restores the three values if possible. The player override calls the base at `D5B658` and performs additional physics and collision work.

The existing [ResetActor3DWithOptions](../sdk/dotnet/src/F4Forge.Net/Actors/Commands/ResetActor3DWithOptions.cs) operation provides a candidate engine-owned path. The native [route](../native/src/modules/actors/item_actions_routes.h) calls Reset3D. The following details matter for a test on this runtime.

1. At `C7431D` the engine considers pending and additional flags. Pending head or face work can change the scheduling decision even when QueueReset is true. The queued path at `C74354` and direct path at `C74369` converge on `CA2550`, including the job call at `C4E1A4`.
2. With process and loaded 3D, the new mask is `(additionalFlags | 0x17) & ~excludeFlags` at `CA2689` through `CA2696`. The helper at `D363C0` ORs it into pending middle-high update3DModel. Existing flags survive the exclusions.
3. Process work through `D02600` can reach `D27280` directly or via a job. The Havok bit test at `D27A89` gates the call to slot 121 at `D27A95` on that branch. Other gates can defer or skip it.

For an isolated NPC experiment use ReloadAll false, QueueReset true, AdditionalFlags Havok and ExcludeFlags Model | Skin | Head | Scale. This contributes only bit 0x100 on the verified mask path. Check for existing pending work first. A successful channel response acknowledges the request only. Count the actual reset calls and inspect the replacement controller on a later frame. Avoid a second direct reset.

### PotentiallyFixRagdollState

The NPC implementation tests niFlags bit 11 at `C670FF`, then requires a process and loaded scene. The recovery path can call SetLifeState with value 1 (Dying) at `C67197` and clears the pending bit at `C6721F`. The player implementation returns immediately. One caller at `C662E7` follows the controller simulation settings step. Another is at `C859A9`.

This operation can enter death processing. Never set the pending bit to create a test case. Observe a real engine recovery and record life state, controller availability and death event count before considering a command.

### CreateActorMover and DestroyActorMover

The creation method calls the old mover's virtual destructor path at `CB0E3D` when the field is populated. It then requests 16 bytes, initializes the replacement and stores it at actor offset 308, or clears the slot on allocation failure. DestroyActorMover invokes the corresponding path at `CB0ECD` and clears the field. The setup call at `CA8623` and [Predestroy](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h) at `C588F9` show the lifecycle pairing. Predestroy first calls Set3D with a null object. The player also has direct calls at `D539EB` and `D53F5F`.

Creating twice can invalidate the first mover. An actor form ID cannot identify a mover generation. Track engine setup and teardown together, including the direct player paths. Test spawn, unload and recreation with the same reference ID. Never destroy a mover just because a plugin is unloading.

### CreateMovementController

The base checks the smart pointer at actor offset 318 and returns if already populated (`C9AB36` to `C9AC57`). Otherwise it allocates, initializes, updates reference ownership and selects a branch using processLevel. One caller is [InitItemImpl](../native/lib/commonlibf4/include/RE/T/TESForm.h) at `C9A949`. The player override performs additional work after the base call even if the controller already existed.

The controller and actor mover are distinct objects. Start with an NPC-only initialization experiment while the engine owns setup. Verify a live process and controller identity through spawn and reload. Do not expose unconditional player recreation or assume that every missing controller needs repair.

## Original movement messages

### ShouldRespondToActorCollision

The registration code references the handler at `CBACE9`. Handler `C9E8B0` resolves the other actor's handle from message offset 10, tests the resolved reference, supplies the original message and smart pointer at `C9E925`, and releases the reference on the path through `C9EB36`.

**The const NPC virtual has a side effect.** A rejection path at `CB1290` calls `D0E7F0`, which reads the process and can set high process bumpTimer at offset 2C0 to negative maximum float. The entry's missing-process branch also reaches this helper. A direct call with no process risks a null dereference. The player returns false immediately. Preserve the original decision and call count. A read-only SDK query that invokes the virtual would be misleading.

### ValidateNewPath

The registration code references handler `C9EB80` at `CBADC7`. At `C9F0DE` it passes the original message to slot 132. The stock NPC method returns immediately. The player can read a referenced object at message offset 18, call `1E01B30`, compare its result with a threshold and take the `C9BEA0` branch. The signature returns void and supplies no path acceptance result.

For both handlers keep the message in the native callback. Do not construct replacement messages from a partial layout. Test stale handles, an absent secondary object, a player path change and an NPC collision. The SDK can receive copied IDs and observed decisions. Any future policy change must be applied once at the original decision point.

## Animation and cache preparation

### HandleDefaultAnimationSwitch

The method checks the process and two engine predicates before tail-calling `CB3560` with false. At `BB1DAC` and `BB1EF5` the callers set middle-high archetypeChangeType (offset 499) to 2 and 1 respectively. They then invoke the switch and HandleItemEquip. This pairing also occurs at `10F803C` and `10F804B`. The shared helper can clear the change type at `CB3782`. Update also calls the helper at `C66107`.

Bind any future operation to a real pending animation change. Verify ordering against HandleItemEquip and ensure that the change is consumed once. Do not assign meanings to the numeric archetype codes without additional evidence.

### PrecacheData

Both vtables point to `CAE700`. The method exits without a process. It calls the cached-owner checks for NPC, undead and combatant faction at `CAE754`, `CAE760` and `CAE76C`. At process level zero it visits eligible actor value definitions from TESDataHandler and calls GetActorValue at `CAE85C`. Additional work includes a lock-protected section at `CAE8D3` through `CAE920`.

A search for direct relative calls and jumps and the standard virtual dispatch displacement 958 did not identify an ordinary caller in this executable. This does not establish that the method is unused or safe at an arbitrary point. Investigate the first real caller and measure the duration of a single warm-up on a loaded NPC. Check repeated invocation and world unload. A void return cannot establish cache readiness.

## Verification boundary

Before enabling an adapter, capture the entry and exit thread, actor ID, world generation, owning phase, call count and the minimum copied state needed for the test. Compare a baseline with an instrumented run. Reject stale work on reload and shutdown. Do not synchronously wait for the game thread from an engine callback. Keep native pointers and message references inside the original call. The shared dispatcher establishes thread affinity only.

The [implementation checklist](api.md#reaactorh) should change only with a working native path, SDK contract and tests. This research adds no callable operations.
