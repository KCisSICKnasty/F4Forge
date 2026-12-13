# Actor perks, values and magic

Run these operations on the game thread. Resolve the actor and related forms
in the same plugin scope and game session. The first six operations are queries.
Use `Execute` for the seven commands.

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
    var point = PerkEntryPoint.ModBreathTimer;
    if (context.Messages.Query(new HasActorPerkEntries(player, point)))
    {
        var entries = context.Messages.Query(new GetActorPerkEntries(player, point));
        // Each entry identifies its owning perk and position within that perk.
    }
}
```

## Contracts

| SDK operation | Result | Channel route | Engine method |
| --- | --- | --- | --- |
| `GetActorPerkRank` | `byte` | `actors.get_perk_rank` | `GetPerkRank` |
| `HasActorPerkEntries` | `bool` | `actors.has_perk_entries` | `HasPerkEntries` |
| `GetActorPerkEntries` | `ActorPerkEntry[]` | `actors.get_perk_entries` | `ForEachPerkEntry` |
| `CanActorUseIdle` | `bool` | `actors.can_use_idle` | `CanUseIdle` |
| `CheckActorCast` | `ActorCastResult` | `actors.check_cast` | `CheckCast` |
| `CheckActorDamageModifier` | `float` | `actors.check_damage_modifier` | `CheckClampDamageModifier` |
| `AddActorPerk` | `bool` | `actors.add_perk` | `AddPerk` |
| `RemoveActorPerk` | `bool` | `actors.remove_perk` | `RemovePerk` |
| `ApplyActorPerksFromBase` | `bool` | `actors.apply_perks_from_base` | `ApplyPerksFromBase` |
| `CheckActorTemporaryModifiers` | `bool` | `actors.check_temporary_modifiers` | `CheckTempModifiers` |
| `RewardActorExperience` | `bool` | `actors.reward_experience` | `RewardExperience` |
| `UseActorSkill` | `bool` | `actors.use_skill` | `UseSkill` |
| `ModifyActorSpecial` | `float` | `actors.modify_special` | `ModBaseActorValue` (indirect notification) |

### Perks

- Pass an explicit byte rank to `AddActorPerk`. The SDK preserves engine rank
  numbering. Read the rank back to check the effect. A zero result can also
  occur when the actor has no active process.
- The [native visitor](../native/src/modules/actors/perk_entries.cpp) supports
  Fallout 4 1.11.240. CommonLibF4 only forward declares the visitor. Before
  enumeration, F4Forge checks the runtime, actor override, dispatch instructions
  and iterator call. An unsupported contract fails the query. The other routes
  operate independently of this check.
- The synchronous visitor copies entry identities in engine order, including
  duplicates. After the visit, the adapter searches loaded PERK definitions for
  the owning form and zero-based index. An empty visit returns an empty array.
  A failed visit or unresolved owner fails the whole query. No engine pointers
  cross the channel or survive the call. A nonempty query may scan every loaded
  perk, so avoid polling it every frame.

### Actor values and magic

- `CheckActorCast` accepts a typed magic item and a dual-cast flag. It returns
  a nullable numeric reason because CommonLibF4 does not define the reason names.
  Success and a missing engine reason both yield null. A reported zero is preserved.
- `CheckActorDamageModifier` accepts a finite signed delta and returns the
  engine's clamped value. `RewardActorExperience` requires a finite nonnegative
  amount and supports optional action target and kill weapon references.
  `UseActorSkill` requires a skill actor value and accepts an optional source form.
- Boolean commands acknowledge completion of the native call. Some actor types
  ignore requests. In particular, the base implementations of `UseSkill` and
  `CheckTempModifiers` do nothing.
- `ModifyActorSpecial` accepts only the seven built-in SPECIAL definitions with
  an installed change handler. It applies a finite delta to the base value once
  and reads it back. Zero skips the write. The engine owns the notification.
  Calling `SPECIALModifiedCallback` separately risks a duplicate notification.

## Verification

The [native tests](../native/src/tests/actor_progression/main.cpp) exercise
routes and visitor results. The [SDK tests](../tests/dotnet/F4Forge.Net.Tests/ChannelTests.ActorProgression.cs)
exercise scoped requests and responses. Game integration remains unverified.

- `ActorProgression.*` reads player state. The active-entry test skips when
  the player has no applicable perk.
- `ActorProgressionChanges.*` requires a disposable session. Set
  `F4FORGE_TEST_DISPOSABLE_ACTOR` to a loaded NPC reference. The perk test also
  requires `F4FORGE_TEST_PERK` for an unused test perk with rank one. The skill
  test requires `F4FORGE_TEST_SKILL` for a skill actor value. Use hexadecimal
  form IDs without a prefix. Tests skip when required fixtures are absent.
  Reload a clean fixture after the run. Cleanup covers the added perk and
  base Strength, while other effects may persist.

The SPECIAL test checks the resulting base value. Verifying the original value,
delta and number of callback invocations still requires observing the engine
during a change. Keep `SPECIALModifiedCallback` open in the checklist.
