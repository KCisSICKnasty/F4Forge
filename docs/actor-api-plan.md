# RE::Actor implementation plan

The [RE::Actor checklist](api.md#reaactorh) at `9e3c7cf` contains 165 declarations from [Actor.h](../native/lib/commonlibf4/include/RE/A/Actor.h), including 109 virtual methods. Two entries are checked and 163 are open. Neighboring classes and inherited methods listed elsewhere are outside this count.

The goal is a working F4Forge capability for every declaration, from the native implementation through a typed .NET contract to an in-game test. The generated checklist remains the implementation record.

| Track | Methods | Proposed treatment |
| --- | ---: | --- |
| Q | 64 | Read-only query. Verify absence of side effects before finalizing the contract. |
| C | 54 | Command with validated inputs and observable results. |
| G | 45 | Establish the native type, lifetime or engine phase first. Then implement a typed query, command or operation restricted to that context. |
| A | 2 | Audit an existing implementation against the full native signature and cover missing options. |

These classifications are provisional. Each method appears once in the delivery tables. Methods grouped in one row share verification work. Each needs its own traceable implementation and tests.

## Foundation and first delivery

1. Reuse [Actor](../sdk/dotnet/src/F4Forge.Net/Objects/Actor.cs), `FormOperation`, `GameObjects` and plugin-scoped channels. Validate every actor and secondary form against its plugin scope, session, current existence and expected type. Add typed forms such as NPC, perk and faction as needed.
2. Add self-registering components under `native/src/modules/actors/` by domain. Separate the engine adapter from route validation. Use the shared game-thread dispatcher and verify the thread at the native boundary. Never wait on the game thread from a synchronous channel handler.
3. Add typed records under `sdk/dotnet/src/F4Forge.Net/Actors/Queries/` and `Commands/` following [operations](operations.md) and [naming](naming.md). Reuse the shared channel and serializer. Avoid per-method exports, a central switch and raw pointers on the wire.
4. Ship the five queries below first, included in stage 1. Test the same query on a player and NPC. Add an invalid form, a different plugin scope, a stale session after loading a save and an off-thread call.
5. Start investigating missing layouts, actual subclass overrides and legal phases for track G during stage 1. Record evidence per supported runtime and keep unresolved methods open with their exact missing prerequisites.

| Proposed SDK query | Proposed route | Result |
| --- | --- | --- |
| `GetActorLevel` | `actors.get_level` | `short` |
| `GetActorSex` | `actors.get_sex` | Validated actor sex enum |
| `GetActorBaseNpc` | `actors.get_npc` | Typed NPC base form via `IFormQuery<TForm>` |
| `IsActorInCombat` | `actors.is_in_combat` | `bool` |
| `IsActorSneaking` | `actors.is_sneaking` | `bool` |

## Delivery stages

| Stage | Area | Q | C | G | A | Total |
| ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 1 | Identity and state | 28 | 0 | 0 | 0 | 28 |
| 2 | Space, sight and presentation | 13 | 7 | 0 | 0 | 20 |
| 3 | Perks, values and magic | 5 | 6 | 2 | 0 | 13 |
| 4 | Factions, crime and perception | 6 | 8 | 3 | 0 | 17 |
| 5 | Inventory and equipment | 4 | 10 | 6 | 2 | 22 |
| 6 | Dialogue, packages and interaction | 3 | 17 | 3 | 0 | 23 |
| 7 | Combat and life cycle | 2 | 5 | 6 | 0 | 13 |
| 8 | Movement, physics and engine updates | 3 | 1 | 25 | 0 | 29 |
| | **Total** | **64** | **54** | **45** | **2** | **165** |

### 1. Identity and state

The [28 query contracts and routes](actor-state.md) are implemented. Standalone
tests cover routing and SDK behavior. In-game verification is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| Q | `GetLevel`, `GetSex`, `GetNPC` | Return a signed 16-bit level, a verified sex enum and a typed NPC base form. Validate the NPC base before calling the asserting CommonLib helper. |
| Q | `GetGhost`, `IsVisible`, `IsSneaking`, `IsJumping`, `IsInCombat`, `HasBeenAttacked` | Return independent booleans. Document the visibility mask separately from a line-of-sight check. |
| Q | `IsFollowing`, `IsCrippled`, `IsQuadruped`, `GetMobilityCrippled` | Preserve the mobility byte and the three predicates. Test an actor without a running AI process. |
| Q | `GetAcrobatics`, `GetCannibal`, `GetVampireFeed` | Distinguish base-class constants from effective player and NPC overrides. |
| Q | `CalculateCachedOwnerIsNPC`, `CalculateCachedOwnerIsUndead`, `CalculateCachedOwnerIsInCombatantFaction` | Return the three cached-owner calculations separately. Verify which owner each describes. |
| Q | `GetAnimationCanBeInterpolated`, `ShouldDoCharacterUpdate`, `ShouldPivotToFaceCamera`, `ShouldHandleEquipNow`, `IsPowerAttackCoolingDown` | Preserve the individual engine decisions and test player and NPC differences. |
| Q | `IsPathValid`, `IsPathing`, `IsPathingComplete`, `GetDesiredSpeed` | Keep path validity, activity, completion and desired speed independent. Test idle and moving actors. |

### 2. Space, sight and presentation

The [13 queries and 7 commands](actor-spatial.md) are implemented. Native and
managed tests exercise the contracts. In-game verification is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| Q | `GetHeading`, `GetEyeHeading`, `GetEyeAngles` | Return heading and both eye angles. Verify units against known rotations. |
| Q | `GetEyeVector`, `GetCurrentEyeLevel`, `GetAimVector`, `CalculateLOSLocation` | Copy vectors, origins and height. Retain the camera-offset option and validate the LOS location enum. |
| Q | `IsAtPoint` | Expose radius and both test flags. Reject negative radii and non-finite coordinates. |
| Q | `GetAlpha`, `Get3DUpdateFlag`, `GetBodyPartData` | Read opacity, a validated 3D update flag and an optional body-part form. Exercise unloaded 3D. |
| Q | `GetMountHandle`, `QLastRiddenMount` | Resolve each handle to an optional actor in the current session. Preserve the distinction between current and last mount. |
| C | `SetHeading`, `SetSneaking`, `SetAlpha`, `SetRefraction` | Validate angles and effect inputs. Preserve the sneaking result and check state after a frame. |
| C | `SetPosition`, `SetLastRiddenMount`, `SetActorStartingPosition` | Expose the controller flag, validate the mount and distinguish current position from the starting position. Restore the test actor. |

### 3. Perks, values and magic

The [6 queries and 7 commands](actor-progression.md) cover 12 actor methods
directly. Entry enumeration requires a verified visitor on runtime 1.11.240.
`ModifyActorSpecial` delegates notification to the engine. Keep
`SPECIALModifiedCallback` open until its arguments and invocation count can be
observed in game. In-game verification of this stage is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| Q | `GetPerkRank`, `HasPerkEntries` | Validate a perk form or entry point. Test absent perks and verify rank numbering before choosing SDK defaults. |
| C | `AddPerk`, `RemovePerk`, `ApplyPerksFromBase` | Compare rank and entries before and after each operation. Verify whether reapplying the base duplicates effects. |
| G | `ForEachPerkEntry` | Implement a native visitor after verifying its interface. Return a copied list to .NET with no callback spanning the channel. |
| Q | `CanUseIdle`, `CheckCast`, `CheckClampDamageModifier` | Type-check idle, magic and actor-value forms. Return both cast eligibility and the reason, and verify the clamp has no side effects. |
| C | `CheckTempModifiers`, `RewardExperience`, `UseSkill` | Validate the actor and relevant forms. Measure modifiers, experience and skill changes separately on disposable fixtures. |
| G | `SPECIALModifiedCallback` | Identify the owning stat-change path and dispatch exactly once with original value and delta. Avoid a duplicate engine notification. |

### 4. Factions, crime and perception

The [8 queries and 9 commands](actor-social.md) cover 16 of the 17 methods.
Two predicates inspect `GetCombatGroup` without retaining a group pointer.
`SetCombatGroup` remains open because the setter stores a borrowed pointer
without updating membership or managing its lifetime. In-game verification
is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| Q | `IsInFaction`, `GetCrimeTrackingFaction`, `GetCrimeGoldValue` | Validate faction identity, allow an absent tracking faction and keep crime gold unsigned. |
| C | `SetCrimeGoldValue`, `ModCrimeGoldValue`, `RemoveCrimeGoldValue`, `TrespassAlarm` | Preserve signed deltas, unsigned totals, ownership and violent-crime flags. Verify the resulting faction balance. |
| C | `GoToPrison`, `PayFine`, `ServePrisonTime` | Establish which actor subclasses implement jail and fine behavior. Verify inventory and location effects only on isolated saves. |
| Q | `GetHostileToActor`, `CheckValidTarget`, `GetCombatStyle` | Validate the other actor or reference. Return a nullable combat-style form. |
| G | `CalculateDetectionFormula` | Establish initialization and ownership of DetectionData. Copy the result and determine whether the call also changes detection state. |
| C | `ForceDetect` | Validate both actors and time arguments. Verify the observable in-game detection transition. |
| G | `GetCombatGroup`, `SetCombatGroup` | Resolve a group from an existing actor and transfer it within a validated scope. Prove lifetime and invalidation before exposing a reference. |

### 5. Inventory and equipment

The [4 queries and 15 commands](actor-items.md) cover 19 of the 22 methods.
This includes the two previously checked methods, now with additional options.
The three engine callbacks remain open until their owning transitions can be
observed without replaying engine work. In-game verification is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| A | `DropObject` | Keep DropItem. Audit multi-stack selection and optional position and rotation. Check the returned world reference and inventory delta. |
| A | `Reset3D` | Keep ResetActor3D. Audit additional flags, exclusions and queue mode. Confirm when the requested rebuild is visible. |
| Q | `GetEquippedItem`, `HasObjects` | Return copied instance data and the matched package object type. Verify modified stacks, empty slots and out parameters. |
| C | `PickUpObject`, `UnequipObject`, `DrinkPotion`, `PlayPickUpSound` | Use validated references and exact stacks. Test the actor-specific unequip path, potion stack ID, pickup counts and sound flags. |
| Q | `GetCurrentAmmo`, `GetCurrentFireLocation` | Validate the equip index. Distinguish missing process, empty slot and missing location. |
| C | `SetCurrentAmmo`, `SetCurrentAmmoCount`, `ReloadWeapon`, `UseAmmo` | Resolve the current instance in native code. Preserve count widths and engine results. Test a changed stack and absent process. |
| C | `SetGunState`, `DrawWeaponMagicHands` | Verify the state enum, draw flag and valid animation transitions on a loaded actor. |
| G | `AttachArrow`, `DetachArrow`, `DoReparentWeapon` | Resolve the current biped and scene state inside the native call. Check scene invalidation on a 3D reset. |
| G | `HandleItemEquip`, `WornArmorChanged`, `WeaponSwingCallBack` | Bind to the owning equipment or animation transition. Reject stale instances and verify that callbacks are not duplicated. |

### 6. Dialogue, packages and interaction

The [3 queries and 19 commands](actor-dialogue.md) cover 22 of the 23 methods.
Playback is limited to one-shot sounds. The engine implementation of
`SetUpTalkingActivatorActor` on 1.11.240 does not write the second actor
output declared by CommonLibF4. Its target ownership and lifetime remain
unverified. Keep this method open. In-game verification is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| Q | `GetResponseString`, `GetSpeakingAnimArchType`, `QSpeakingDone` | Copy the response string immediately, return an optional keyword and preserve the speech completion flag. |
| C | `SetSpeakingDone`, `SetInDialoguewithPlayer`, `EndDialogue` | Check dialogue ownership and verify the state after completion or interruption. |
| G | `InitiateDialogue`, `SetUpTalkingActivatorActor` | Verify package-location lifetime and both actor outputs. Cover missing targets and dialogue cancellation. |
| G | `UpdateVoiceTimer` | Determine the engine timer phase and force semantics before allowing updates. |
| C | `EndInterruptPackage`, `InitiateDoNothingPackage`, `InitiateGetUpPackage`, `InitiateFlee`, `PutCreatedPackage` | Validate package, cell and reference arguments. Use named options for booleans and distances. Check interruption and recovery. |
| C | `PutActorInChairBedQuick`, `PutActorOnMountQuick`, `StopInteractingQuick` | Validate furniture and interaction state. Test entering, leaving and invalid targets. |
| C | `PerformAction`, `PlaySoundByEditorName` | Validate the action and optional target. Copy sound status and define cleanup for looping audio. |
| C | `SetCannibal`, `SetVampireFeed`, `InitiateCannibalPackage`, `InitiateVampireFeedPackage` | Check effective overrides and target or furniture requirements. Verify the package ends and test state is restored. |

### 7. Combat and life cycle

The [3 queries and 9 commands](actor-combat.md) cover 11 of the 13 methods.
`GetActorLifeState` also reads the state field needed to check transitions.
`RequestActorDeath` uses the engine queue that dispatches `KillImpl` on
1.11.240. Keep `DoHitMe` open until the hit job can provide valid hit data
and `KillDying` open until its animation phase can guarantee one invocation.
In-game verification is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| Q | `GetPowerAttackPercent`, `GetUsesAttackPercents` | Verify the attack type enum and effective subclass behavior. Preserve the byte result. |
| C | `SetBeenAttacked`, `ClearAttackStates`, `ExitCover`, `StopCombat`, `StartPowerAttackCoolDown` | Check prerequisites and verify flags, combat and cooldown transitions on a disposable NPC. |
| G | `HandleHealthDamage`, `DoHitMe` | Identify the engine damage context, valid source lifetime and required hit data. Verify a single event sequence. |
| G | `SetLifeState`, `KillDying`, `KillImpl`, `Resurrect` | Model legal state transitions. Verify death and restoration with a temporary NPC, including event order and inventory effects. |

### 8. Movement, physics and engine updates

The first [5 queries and 8 commands](actor-movement.md) cover 11 of the 29
methods. Two queries read back controller flags and graph decisions. The
filter adapter uses the verified character controller receiver on 1.11.240.
The stock avoidance method has no effect. Movement adjustment works on
copies of the deltas. The SDK never calls Move as part of that calculation.
The [research on the remaining 18 methods](actor-movement-research.md)
maps their entry points, player overrides, side effects and test prerequisites.
In-game verification is pending.

| Track | Native methods | Contract and verification |
| --- | --- | --- |
| Q | `GetCollisionFilter`, `GetCurrentCollisionGroup`, `GetClosestBone` | Copy the filter, group and bone description. Never retain scene pointers across updates. |
| C | `SetAvoidanceDisabled` | Verify the effective override and actor movement prerequisites. |
| G | `Move`, `ModifyMovementData` | Establish simulation timing. Copy resulting deltas and expose controller availability without passing an address. |
| G | `ResetHavokPhysics`, `PotentiallyFixRagdollState` | Verify physics ownership and the valid point for resets or recovery on a test actor. |
| G | `CreateActorMover`, `DestroyActorMover`, `CreateMovementController` | Verify ownership and lifecycle pairing. Prevent double creation or destruction and use of a stale mover. |
| G | `ShouldRespondToActorCollision`, `ValidateNewPath` | Require genuine collision and path messages during their valid lifetime. Check the other actor handle. |
| G | `ComputeMotionFeedbackSpeedAndDirection`, `UpdateFeedbackGraphSpeedAndDirection` | Verify the output layout and ownership. Carry copied feedback between calculation and graph update only in a valid phase. |
| G | `UpdateCharacterControllerSimulationSettings`, `UpdateFadeSettings`, `ProcessTracking` | Resolve the current controller or scene node at the permitted phase. Exercise unload and 3D replacement. |
| G | `HandleDefaultAnimationSwitch`, `PrecacheData` | Establish animation and resource prerequisites and verify invalidation on reload. |
| G | `Update`, `UpdateNoAI`, `UpdateNonRenderSafe`, `UpdateMotionDrivenState` | Identify the exact update phase and delta source for each variant. Prevent recursive entry and duplicate ticks. |
| G | `UpdateActor3DPosition`, `UpdateAlpha`, `UpdateCombat`, `UpdateCombatControllerSettings`, `UpdateSprinting` | Verify each subsystem update independently during the owning engine phase. Confirm normal updates continue afterwards. |

## Native constraints to resolve early

- The current header only forward-declares several types, including `PerkEntryVisitor`, `PackageLocation`, `CombatGroup`, `MovementMessageNewPath`, `MovementMessageActorCollision` and `ActorMotionFeedbackOutput`. Establish whether each can be borrowed from the engine, needs a verified adapter or requires additional definitions. Never infer layout from a pointer declaration.
- Several base virtuals have empty bodies or constant results. Inspect actual player and NPC behavior. A successful dispatch alone cannot prove that a requested effect occurred.
- A game-thread check does not establish a valid animation, physics or update phase. Bind phase-specific work to a verified native context. Keep engine-owned objects inside the callback, reject expired contexts and expose copied results. Observing an event alone does not implement the method.
- The [equipment adapter](../native/src/modules/actors/equipment.cpp) passes null drop transforms and fixed reset options. [UnequipItem uses the equipment manager](../native/src/modules/actors/equip.h). Verify the distinct actor method separately.
- Prefer new files and automatic discovery. Before changing completed code, identify the exact files and why an extension cannot supply the required behavior, then obtain the approval required by the repository.

## Acceptance for each method

1. Record the signature, operation, route, inputs, return value, supported actors and runtime conditions. Preserve false, zero, missing value and rejection as distinct outcomes where applicable.
2. Add native route tests under `native/src/tests/actors/` or a dedicated standalone target. Verify exact forwarding, invalid inputs, missing dependencies, shutdown and registration cleanup.
3. Add .NET tests under `tests/dotnet/F4Forge.Net.Tests/` for ownership, session, serialization, error boundaries and typed results. Run standalone targets, the hosting test and managed suite without the game.
4. Add a named case under `tests/game/F4Forge.GameTests/Actors/`. Check observable results in game on the supported runtime using a dedicated profile. Use temporary NPCs and disposable saves for persistent changes. Verify restoration or reload the clean fixture. Record any untested path explicitly.
5. Update manual checks in `docs/api.md` only after the real implementation and evidence are present. Regenerate the checklist, run the generator self-test and reconcile signatures with the tables. No placeholder, unsupported response or test double counts as completion.
