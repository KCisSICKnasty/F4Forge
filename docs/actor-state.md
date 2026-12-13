# Actor identity and state

The 28 queries in `F4Forge.Net.Actors.Queries` below use the same scoped `Actor` as
`GetActorValue`. Call them on the game thread. When starting on another thread,
use a synchronous delegate with `GameThread.RunAsync`. After loading a save,
resolve the actor again before querying it.

```csharp
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;

var objects = new GameObjects(context.Messages);
var player = objects.Query(new GetPlayer());
if (player is not null)
{
    short level = context.Messages.Query(new GetActorLevel(player));
    ActorSex sex = context.Messages.Query(new GetActorSex(player));
    Npc? definition = objects.Query(new GetActorBaseNpc(player));
    bool sneaking = context.Messages.Query(new IsActorSneaking(player));
}
```

`Actor` identifies a world reference. `Npc` identifies an NPC_ base record.
The form query returns a scoped definition through `GameObjects.Query` and a
copied `FormSnapshot?` through `IMessageChannel.Query`. No native pointers are
retained. The sex enum preserves the engine values for male, female and unspecified.

| SDK query | SDK result | Channel route | RE::Actor method |
| --- | --- | --- | --- |
| `GetActorLevel` | `short` | `actors.get_level` | `GetLevel` |
| `GetActorSex` | `ActorSex` | `actors.get_sex` | `GetSex` |
| `GetActorBaseNpc` | `Npc?` | `actors.get_npc` | `GetNPC` |
| `IsActorGhost` | `bool` | `actors.is_ghost` | `GetGhost` |
| `IsActorVisible` | `bool` | `actors.is_visible` | `IsVisible` |
| `IsActorSneaking` | `bool` | `actors.is_sneaking` | `IsSneaking` |
| `IsActorJumping` | `bool` | `actors.is_jumping` | `IsJumping` |
| `IsActorInCombat` | `bool` | `actors.is_in_combat` | `IsInCombat` |
| `HasActorBeenAttacked` | `bool` | `actors.has_been_attacked` | `HasBeenAttacked` |
| `IsActorFollowing` | `bool` | `actors.is_following` | `IsFollowing` |
| `IsActorCrippled` | `bool` | `actors.is_crippled` | `IsCrippled` |
| `IsActorQuadruped` | `bool` | `actors.is_quadruped` | `IsQuadruped` |
| `GetActorMobilityCrippled` | `byte` | `actors.get_mobility_crippled` | `GetMobilityCrippled` |
| `GetActorAcrobatics` | `float` | `actors.get_acrobatics` | `GetAcrobatics` |
| `GetActorCannibal` | `bool` | `actors.get_cannibal` | `GetCannibal` |
| `GetActorVampireFeed` | `bool` | `actors.get_vampire_feed` | `GetVampireFeed` |
| `IsActorCachedOwnerNpc` | `bool` | `actors.cached_owner_is_npc` | `CalculateCachedOwnerIsNPC` |
| `IsActorCachedOwnerUndead` | `bool` | `actors.cached_owner_is_undead` | `CalculateCachedOwnerIsUndead` |
| `IsActorCachedOwnerInCombatantFaction` | `bool` | `actors.cached_owner_is_in_combatant_faction` | `CalculateCachedOwnerIsInCombatantFaction` |
| `CanInterpolateActorAnimation` | `bool` | `actors.can_interpolate_animation` | `GetAnimationCanBeInterpolated` |
| `ShouldUpdateActorCharacter` | `bool` | `actors.should_do_character_update` | `ShouldDoCharacterUpdate` |
| `ShouldActorPivotToFaceCamera` | `bool` | `actors.should_pivot_to_face_camera` | `ShouldPivotToFaceCamera` |
| `ShouldActorHandleEquipNow` | `bool` | `actors.should_handle_equip_now` | `ShouldHandleEquipNow` |
| `IsActorPowerAttackCoolingDown` | `bool` | `actors.is_power_attack_cooling_down` | `IsPowerAttackCoolingDown` |
| `IsActorPathValid` | `bool` | `actors.is_path_valid` | `IsPathValid` |
| `IsActorPathing` | `bool` | `actors.is_pathing` | `IsPathing` |
| `IsActorPathingComplete` | `bool` | `actors.is_pathing_complete` | `IsPathingComplete` |
| `GetActorDesiredSpeed` | `float` | `actors.get_desired_speed` | `GetDesiredSpeed` |

## Preconditions and errors

Each request carries `formId` and `session`. The host validates the game thread,
world readiness and session before resolving a live actor and its NPC base.
An unavailable actor, invalid enum or non-finite result fails the query.
The three path queries and desired speed also require an active AI process.
A missing process raises a channel error so callers can distinguish it from a
valid idle state. Visibility reports engine flags and does not trace line of sight.

The [standalone route tests](../native/src/tests/actor_state/main.cpp) verify
dispatch against a test actor. The [in-game suite](../tests/game/F4Forge.GameTests/Actors/ActorStateTests.cs)
uses the filter `ActorState.*`. Its non-player case skips when no matching reference
is available on the first ACHR page. Stable reads within one frame check dispatch,
while changes during movement require a separate gameplay check.
