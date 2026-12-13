# Actor movement and physics

Use the game thread and an actor from the calling plugin's current session.
The SDK returns copies. It never holds a controller, scene node or process
between calls.

```csharp
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

// npc is an active NPC in an attached cell.
var filter = context.Messages.Query(new GetActorCollisionFilter(npc));
var group = context.Messages.Query(new GetActorCurrentCollisionGroup(npc));
var step = new ModifyActorMovementData(npc, 1f / 60, new Position(1, 0, 0), default);
ActorMovementDelta adjusted = context.Messages.Execute(step);
```

## Contracts

| SDK operation | Result | Channel route | Native source |
| --- | --- | --- | --- |
| `GetActorCollisionFilter` | `ActorCollisionFilter?` | `actors.get_collision_filter` | `GetCollisionFilter` |
| `GetActorCurrentCollisionGroup` | `uint` | `actors.get_current_collision_group` | `GetCurrentCollisionGroup` |
| `GetActorClosestBone` | `ActorBone?` | `actors.get_closest_bone` | `GetClosestBone` |
| `GetActorControllerFlags` | `uint?` | `actors.get_controller_flags` | `bhkCharacterController::flags` |
| `GetActorMotionState` | `ActorMotionState` | `actors.get_motion_state` | `HighProcessData` graph flags |
| `SetActorAvoidanceDisabled` | `ActorAvoidanceResult` | `actors.set_avoidance_disabled` | `SetAvoidanceDisabled` |
| `ModifyActorMovementData` | `ActorMovementDelta` | `actors.modify_movement_data` | `ModifyMovementData` |
| `UpdateActorControllerSimulationSettings` | `uint` | `actors.update_controller_simulation_settings` | `UpdateCharacterControllerSimulationSettings` |
| `UpdateActorFadeSettings` | `uint` | `actors.update_fade_settings` | `UpdateFadeSettings` |
| `UpdateActorCombatControllerSettings` | `uint` | `actors.update_combat_controller_settings` | `UpdateCombatControllerSettings` |
| `UpdateActorMotionDrivenState` | `ActorMotionState` | `actors.update_motion_driven_state` | `UpdateMotionDrivenState` |
| `UpdateActor3DPosition` | `Position` | `actors.update_3d_position` | `UpdateActor3DPosition` |
| `UpdateActorAlpha` | `float` | `actors.update_alpha` | `UpdateAlpha` |

### Collision and scene data

- A missing character controller returns null from the filter and flags
  queries. An existing controller can return zero or all bits set. The
  filter preserves the full 32-bit value and decodes layer, biped part,
  no-collision, linked-group and system-group fields using the CFilter masks.
- The filter describes the actor's own controller. The independent
  `GetCurrentCollisionGroup` engine call can use the mount's controller
  and can return zero when a controller is missing.
- On Fallout 4 1.11.240, the address named `Actor::GetCollisionFilter`
  in CommonLibF4 (ID 2277949) expects a collision object and an output
  buffer. The call in `GetCurrentCollisionGroup` (ID 2229993, offset 0x5F)
  passes the character controller. The adapter checks the runtime and
  both instruction sequences before calling the reader. It rejects an
  unverified runtime or modified code.
- Supply a world-space impact location and a movement direction to the
  closest bone query. Components must be finite and the squared direction
  length must be a normal positive float. Missing loaded 3D or a scene
  replacement fails the request. No matching bone returns null. The
  returned name can be empty.

### Movement and refresh commands

All commands and the motion state query require loaded 3D, an attached
cell, a living enabled actor, middle-high and high process data and no
queued death. Only the avoidance command accepts a player. The remaining
commands target NPCs because player overrides can consume pending input
or implement different behavior.

- Avoidance requires a movement controller. Both stock virtuals at slot
  0xC8 on 1.11.240 point to the same empty method (ID 2718265). The SDK
  returns `NoEffect` for that verified method. `Dispatched` means an
  unrecognized implementation returned without a readable setting.
- Movement adjustment passes a positive finite time step in seconds,
  translation in game units and angular change in radians. The NPC method
  modifies caller-owned vectors. It can suppress or scale translation.
  The SDK returns both vectors and never advances the simulation.
- Controller commands use the NPC's current character controller. The
  stock simulation, fade and combat refreshes on 1.11.240 affect bits
  20, 18 and 14 respectively. Combat refresh requires active combat.
  The commands return the resulting flag word and reject controller
  replacement during the call.
- Motion refresh requires a movement controller and returns the last
  graph rotation and movement decisions stored in the high process.
  The scene position command synchronizes the NPC root from the reference
  and returns its local translation. Root replacement fails the call.
  Alpha refresh returns the effective opacity after recomputation.

## Pending engine contexts

The remaining 18 methods are open in the [implementation plan](actor-api-plan.md).
See the [1.11.240 call sites and test plan](actor-movement-research.md) for
the native evidence behind each restriction.

- `UpdateNoAI` forwards to the virtual `UpdateActor3DPosition` on this build.
  Calling both would refresh the scene twice.
- `Move`, `Update`, `UpdateNonRenderSafe`, `UpdateCombat`,
  `UpdateSprinting` and `ProcessTracking` need the owning update phase.
  Repeating a tick from an ordinary game-thread message can advance
  simulation, tracking or resource consumption twice.
- `ResetHavokPhysics` and `PotentiallyFixRagdollState` need a verified
  physics transition. Mover creation, destruction and movement controller
  creation need exclusive lifecycle ownership to avoid stale references.
- Collision response and path validation require the original engine
  messages. Default animation switches and precaching need the animation
  transition or resource preparation context.
- On 1.11.240 motion feedback computation writes two floats and can change
  `HighProcessData::motionFeedbackTimer`. The graph update consumes those
  floats. The SDK still needs a way to run the pair once during the same
  engine update without duplicating timer changes.

## Verification

Standalone tests cover missing objects, model and controller replacement,
invalid inputs, non-finite output, command forwarding, session and thread
checks and route cleanup. Managed tests cover scope, serialization, filter
masks, vector validation and typed results.

The in-game suites have been built and have not been run. `ActorMovement`
reads the player's controller and graph state. Its bone test requires
`F4FORGE_TEST_DISPOSABLE_ACTOR` set to a loaded humanoid NPC reference ID.
For `ActorMovementChanges`, use an isolated session without saving and a
runtime-created NPC with a hexadecimal reference ID beginning with FF.
Select one value of `F4FORGE_TEST_MOVEMENT_SCENARIO` per run.

| Value | Required setup and checks |
| --- | --- |
| `deltas` | Verify the stock avoidance result and confirm that adjusting deltas leaves the NPC position unchanged. |
| `controller` | Use a standing NPC with a character controller. Verify simulation and fade flags against a fresh query. |
| `combat` | Use an NPC in combat. Check the combat refresh and preservation of unrelated flags. |
| `scene` | Use a stationary NPC with an active animation graph. Compare motion, local translation and opacity with independent queries. |
