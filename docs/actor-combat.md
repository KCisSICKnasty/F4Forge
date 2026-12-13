# Actor combat and life cycle

Call these operations on the game thread. Resolve the actor and any damage
source in the same plugin scope and world session. The native component
retains the references for the duration of the call.

```csharp
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Operations;

// npc is a resolved actor with loaded 3D and an active high process.
var state = context.Messages.Query(new GetActorLifeState(npc));
if (state == ActorLifeState.Restrained)
{
    var release = new SetActorLifeState(npc, state, ActorLifeState.Alive);
    ActorLifeState observed = context.Messages.Execute(release);
}
```

## Contracts

| SDK operation | Result | Channel route | Native source |
| --- | --- | --- | --- |
| `DoesActorUseAttackPercents` | `bool` | `actors.uses_attack_percents` | `GetUsesAttackPercents` |
| `GetActorPowerAttackPercent` | `byte` | `actors.get_power_attack_percent` | `GetPowerAttackPercent` |
| `GetActorLifeState` | `ActorLifeState` | `actors.get_life_state` | `ActorState::lifeState` field |
| `SetActorBeenAttacked` | `bool` | `actors.set_been_attacked` | `SetBeenAttacked` |
| `ClearActorAttackStates` | `bool` | `actors.clear_attack_states` | `ClearAttackStates` |
| `ExitActorCover` | `bool` | `actors.exit_cover` | `ExitCover` |
| `StopActorCombat` | `bool` | `actors.stop_combat` | `StopCombat` |
| `StartActorPowerAttackCooldown` | `bool` | `actors.start_power_attack_cooldown` | `StartPowerAttackCoolDown` |
| `SetActorLifeState` | `ActorLifeState` | `actors.set_life_state` | `SetLifeState` |
| `ResurrectActor` | `ActorLifeState` | `actors.resurrect` | `Resurrect` |
| `HandleActorHealthDamage` | `ActorDeathStatus` | `actors.handle_health_damage` | `HandleHealthDamage` |
| `RequestActorDeath` | `ActorDeathStatus` | `actors.request_death` | `KillImpl` via the engine queue |

All commands except resurrection require a living actor with loaded 3D,
a high process, middle-high process data and no queued death. The queries
require a live reference with a valid NPC base.

- CommonLibF4 forward-declares `POWER_ATTACK_TYPE`. Pass the signed engine
  code through unchanged. The stock player and NPC implementations on
  1.11.240 report false and zero. The SDK preserves the entire byte.
- The attacked flag and cooldown commands return the effective value.
  The stock NPC cooldown method does nothing. The player has a timer.
- Clearing attack states and exiting cover return true when the call
  returns. The engine supplies no completion result for either animation.
  Stopping combat returns the inverse of the immediate combat flag.
- `SetActorLifeState` compares the expected state before making the call.
  It accepts Alive to Unconscious or Restrained and the reverse of each.
  Other transitions remain engine-owned. This operation changes the life
  state only. It does not arrange AI packages or animation sequences.
- Life cycle changes exclude the player, NPCs in a kill move and pending
  or deferred deaths. Resurrection requires a dead NPC with middle-high
  process data. Set both inventory reset and 3D attachment options explicitly.

## Death requests

Both paths require an Alive NPC. Essential, protected, invulnerable,
ghost and damage-disabled actors are excluded. Supply a finite nonnegative
damage magnitude and an optional actor source. The source can be null.

`HandleActorHealthDamage` handles the aftermath of a health change. It
requires finite health at or below zero and never subtracts health.
On 1.11.240 the engine checks health again and requests death with events
enabled and immediate ragdoll disabled.

`RequestActorDeath` can run at positive health. The 1.11.240 entry point
at Address Library ID 2229715 checks for an existing job, records the
source handle and forwards the options to the engine queue. The worker
at ID 2229323 dispatches `KillImpl` through slot 0x117. The adapter
verifies the runtime and instruction patterns before using this path.
Other runtimes and mismatched code are rejected.

`ActorDeathStatus` copies the life state and current queue flag immediately
after dispatch. A queued job may still report Alive. Subscribe to
`ActorDiedEvent` before issuing the command and filter by actor ID for
completion. Wait asynchronously outside the game thread. With
`SendEvent: false`, check the life state on a later game tick instead.

`DoHitMe` requires the original hit job and valid references in its
`HitData`. Replaying a previous hit could apply it twice. `KillDying`
runs during death processing. A Dying flag alone cannot tell whether
the animation callback has already run. Both entries remain open.

## Verification

The standalone native fixture exercises all routes through the channel.
Managed tests cover argument serialization, related form ownership, stale
sessions, effective values and both immediate and queued death results.
The in-game suites have not been run.

`ActorCombat` reads player defaults and optionally the NPC selected by
`F4FORGE_TEST_DISPOSABLE_ACTOR`. For `ActorCombatChanges`, set that variable
to a runtime-created NPC reference ID in hexadecimal starting with FF.
Use an isolated game session without saving. Select one scenario using
`F4FORGE_TEST_COMBAT_SCENARIO`.

| Value | Required setup and checks |
| --- | --- |
| `flags` | Toggle and restore the attacked flag. Compare the cooldown result with the query. |
| `stop` | Start in combat. Clear attack states, exit cover and verify combat stops. |
| `restrain` | Restrain the NPC and restore Alive with an expected-state check. |
| `death` | Give the NPC at least one stimpak. Request death, wait for a single completion event, resurrect and compare the stimpak count. |
| `health` | Use the same inventory setup with health already at or below zero, life state still Alive and no pending death. Exercise health handling and the same restoration checks. |

The last two scenarios can change inventory, AI and world state even after
resurrection. Comparing the stimpak count only checks that item.
