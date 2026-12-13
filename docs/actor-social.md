# Actor factions, crime and perception

Run these operations on the game thread. Resolve all forms in the same plugin
scope and game session. Use `GameObjects.Query` for the two optional typed
definitions. A missing or deleted definition produces null.

```csharp
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

// actor and observer are resolved Actor instances.
var objects = new GameObjects(context.Messages);
var faction = objects.Query(new GetActorCrimeTrackingFaction(actor));
if (faction is not null)
{
    uint balance = context.Messages.Query(new GetActorCrimeGold(actor, faction));
    bool member = context.Messages.Query(new IsActorInFaction(actor, faction));
}

bool hostile = context.Messages.Query(new IsActorHostileTo(observer, actor));
bool shared = context.Messages.Query(new DoActorsShareCombatGroup(observer, actor));
```

## Contracts

The first eight operations are queries. Use `Execute` for the remaining nine.
A boolean command result acknowledges that the engine call returned. Verify
the effect separately, especially when a request changes the world over time.

| SDK operation | Result | Channel route | RE::Actor method |
| --- | --- | --- | --- |
| `IsActorInFaction` | `bool` | `actors.is_in_faction` | `IsInFaction` |
| `GetActorCrimeTrackingFaction` | `Faction?` | `actors.get_crime_tracking_faction` | `GetCrimeTrackingFaction` |
| `GetActorCrimeGold` | `uint` | `actors.get_crime_gold` | `GetCrimeGoldValue` |
| `IsActorHostileTo` | `bool` | `actors.is_hostile_to` | `GetHostileToActor` |
| `IsValidActorTarget` | `bool` | `actors.is_valid_target` | `CheckValidTarget` |
| `GetActorCombatStyle` | `CombatStyle?` | `actors.get_combat_style` | `GetCombatStyle` |
| `HasActorCombatGroup` | `bool` | `actors.has_combat_group` | `GetCombatGroup` |
| `DoActorsShareCombatGroup` | `bool` | `actors.shares_combat_group` | `GetCombatGroup` |
| `SetActorCrimeGold` | `bool` | `actors.set_crime_gold` | `SetCrimeGoldValue` |
| `ModifyActorCrimeGold` | `uint` | `actors.modify_crime_gold` | `ModCrimeGoldValue` |
| `RemoveActorCrimeGold` | `bool` | `actors.remove_crime_gold` | `RemoveCrimeGoldValue` |
| `RaiseActorTrespassAlarm` | `bool` | `actors.raise_trespass_alarm` | `TrespassAlarm` |
| `SendActorToPrison` | `bool` | `actors.send_to_prison` | `GoToPrison` |
| `PayActorFine` | `bool` | `actors.pay_fine` | `PayFine` |
| `ServeActorPrisonTime` | `bool` | `actors.serve_prison_time` | `ServePrisonTime` |
| `ForceActorDetection` | `bool` | `actors.force_detection` | `ForceDetect` |
| `CalculateActorDetection` | `ActorDetection` | `actors.calculate_detection` | `CalculateDetectionFormula` |

## Crime and jail

- `Faction` and `CombatStyle` wrap FACT and CSTY definitions. A trespass
  report needs a property reference and a faction or NPC base definition as
  its owner. The command passes the signed crime argument through unchanged.
- Crime gold totals are unsigned. The violent flag selects the category to
  change. The modification result is the raw unsigned engine result. Read
  `GetActorCrimeGold` to check the combined balance. On 1.11.240 the player
  implementation of `RemoveCrimeGoldValue` adds a signed amount to the
  counters and clamps at zero. Pass a negative amount to reduce them.
- The player overrides the base actor's empty prison and fine methods on
  1.11.240. These commands reject NPCs. A jail request requires a live jail
  marker and, for item removal, both storage containers. Moving after a fine
  requires a wait marker. Confiscation requires a stolen item container.
  Serving time requires an active prison faction, jail marker and sentence.

## Perception and group lifetime

Hostility, target validation, group comparison and detection require a target
different from the acting character. Target validation accepts any live reference.
The other operations require an actor. Detection also requires active processes
and loaded 3D on both sides. Forced detection takes a finite, nonnegative time.

The [native adapter](../native/src/modules/actors/social.cpp) calls the detection
initializer used by the game on 1.11.240 (Address Library ID 2235149). It checks
the version and initializer instructions before use. The layout alone omits
defaults such as the two initial levels of -1000. The calculation uses a local
buffer and returns signed levels, the raw type code, location and observation
flags. Treat calculation as a command because it can interact with engine
detection state. Other routes do not depend on this initializer.

The two group queries inspect pointers only during the synchronous call.
Two actors with no group never count as sharing one. On 1.11.240, the actor
and player implementations of `SetCombatGroup` only store a pointer. The NPC
implementation can also ignore the request when the combat controller is
absent. Before exposing transfers, identify the engine operation that maintains
membership and guarantees group lifetime when either actor leaves combat,
unloads or changes session. A strong reference to the source actor alone
does not establish group ownership.

## Verification

The [native fixture](../native/src/tests/actor_social/main.cpp) exercises route
validation and dispatch. The [managed tests](../tests/dotnet/F4Forge.Net.Tests/ChannelTests.ActorSocial.cs)
cover typed lookups, argument validation and response decoding. The actual
engine behavior still needs in-game verification.

- `ActorSocial.*` reads player state. The paired checks also need a loaded
  NPC reference in `F4FORGE_TEST_DISPOSABLE_ACTOR`.
- `ActorSocialChanges.*` requires a disposable save. Select exactly one
  scenario with `F4FORGE_TEST_SOCIAL_SCENARIO`. Unselected scenarios skip.
  Use hexadecimal form IDs without a prefix. Reload a clean fixture after
  each run. Only the gold scenario attempts to restore the original balance.

| Scenario | Required fixture |
| --- | --- |
| `gold` | `F4FORGE_TEST_CRIME_FACTION` with a zero player balance. |
| `trespass` | `F4FORGE_TEST_PROPERTY` owned by `F4FORGE_TEST_CRIME_FACTION`. |
| `fine` | Outstanding debt to `F4FORGE_TEST_CRIME_FACTION` and enough funds to pay it. |
| `jail` | `F4FORGE_TEST_CRIME_FACTION` with a functioning jail. |
| `sentence` | Player already serving a sentence. |
| `detection` | Active, loaded NPC in `F4FORGE_TEST_DISPOSABLE_ACTOR` near the player. |

The jail, sentence and alarm scenarios check dispatch. Check location,
inventory, elapsed time and alarm effects in the isolated session. The detection
scenario checks that both calculations return finite coordinates. A later
observation is needed to confirm the forced transition.
