# Actor dialogue, packages and interaction

Use the game thread. All form arguments must belong to the same plugin scope
and game session. The three queries accept a live actor with a valid NPC base.
The nineteen commands require a living actor with a high AI process and loaded
3D. Supply the NPC as the speaker when starting or ending a conversation.

```csharp
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

// speaker and listener are scoped actors. The engine chooses both locations.
var objects = new GameObjects(context.Messages);
bool accepted = context.Messages.Execute(new StartActorDialogue(speaker, listener));
if (accepted)
{
    string response = context.Messages.Query(new GetActorResponse(speaker));
    Keyword? archetype = objects.Query(new GetActorSpeakingArchetype(speaker));
}
```

## Contracts

| SDK operation | Result | Channel route | RE::Actor method |
| --- | --- | --- | --- |
| `GetActorResponse` | `string` | `actors.get_response` | `GetResponseString` |
| `GetActorSpeakingArchetype` | `Keyword?` | `actors.get_speaking_archetype` | `GetSpeakingAnimArchType` |
| `IsActorSpeakingDone` | `bool` | `actors.is_speaking_done` | `QSpeakingDone` |
| `SetActorSpeakingDone` | `bool` | `actors.set_speaking_done` | `SetSpeakingDone` |
| `SetActorInDialogueWithPlayer` | `bool` | `actors.set_in_dialogue_with_player` | `SetInDialoguewithPlayer` |
| `EndActorDialogue` | `bool` | `actors.end_dialogue` | `EndDialogue` |
| `StartActorDialogue` | `bool` | `actors.start_dialogue` | `InitiateDialogue` |
| `UpdateActorVoiceTimer` | `float` | `actors.update_voice_timer` | `UpdateVoiceTimer` |
| `EndActorInterruptPackage` | `bool` | `actors.end_interrupt_package` | `EndInterruptPackage` |
| `StartActorDoNothingPackage` | `bool` | `actors.start_do_nothing_package` | `InitiateDoNothingPackage` |
| `StartActorGetUpPackage` | `bool` | `actors.start_get_up_package` | `InitiateGetUpPackage` |
| `StartActorFlee` | `bool` | `actors.start_flee` | `InitiateFlee` |
| `AssignActorPackage` | `bool` | `actors.assign_package` | `PutCreatedPackage` |
| `PlaceActorInFurniture` | `bool` | `actors.place_in_furniture` | `PutActorInChairBedQuick` |
| `PlaceActorOnMount` | `bool` | `actors.place_on_mount` | `PutActorOnMountQuick` |
| `StopActorInteraction` | `bool` | `actors.stop_interaction` | `StopInteractingQuick` |
| `PerformActorAction` | `bool` | `actors.perform_action` | `PerformAction` |
| `PlayActorSound` | `ActorSoundStatus` | `actors.play_sound` | `PlaySoundByEditorName` |
| `SetActorCannibal` | `bool` | `actors.set_cannibal` | `SetCannibal` |
| `SetActorVampireFeed` | `bool` | `actors.set_vampire_feed` | `SetVampireFeed` |
| `StartActorCannibalPackage` | `bool` | `actors.start_cannibal_package` | `InitiateCannibalPackage` |
| `StartActorVampireFeedPackage` | `bool` | `actors.start_vampire_feed_package` | `InitiateVampireFeedPackage` |

### Speech and dialogue

The response is an immediate copy of the engine string. An empty string is
valid. The speaking animation keyword may be absent. Speech completion is
independent of whether a dialogue package is active.

- `StartActorDialogue` requires a different active partner and rejects an
  already running in-game dialogue package on either side. On 1.11.240 the
  player override returns false. Each optional location comes from a
  persistent PACK definition with a location. The engine copies the source
  locations during initiation. Null uses the engine default. No package
  location address is stored or exposed to managed code.
- `EndActorDialogue` requires an NPC with a current or run-once in-game
  dialogue package. `SetActorInDialogueWithPlayer` requires the player as
  the current partner. `SetActorSpeakingDone` returns the flag read back
  immediately, so false can be the intended result.
- `UpdateActorVoiceTimer` requires an active conversation, unfinished speech
  and a finite positive timer. The engine uses forced updates during line
  transitions. The command forwards the force flag and reads back the timer.
  Each call can advance the engine state. Avoid polling it or scheduling
  another update on every frame.
- `SetUpTalkingActivatorActor` remains open. On 1.11.240 the actor and player
  slot 0xF7 returns the supplied target without writing the additional actor
  output in the header. The routine also changes target state. A valid
  talking-activator target and its ownership must be established before
  exposing this method.

### Packages and interactions

The typed forms `ActorPackage`, `Cell` and `ActorAction` correspond to PACK,
CELL and AACT. A package's `Created` flag must match its actual runtime origin.
`Temporary` independently selects the package path. Ending an interrupt
requires an active run-once package. The get-up command requires a seated or
sleeping actor.

Flee distances must be finite and nonnegative. The source must differ from
the actor. A destination cell and destination reference may be supplied
independently. When both are present, the reference must belong to that cell.

Furniture placement requires an idle actor and a loaded FURN reference with
the specified zero-based marker. Mount placement uses the current live mount.
Stopping an interaction requires an interaction or a sit/sleep state.
`PerformActorAction` accepts an optional target reference.

Both feeding flag commands return the effective state after the virtual call.
On 1.11.240 the actor and player setters can ignore the request. The cannibal
package takes a loaded dead target. The vampire feed package takes an active
target. If furniture is supplied, that target must be using it.

### Sound and return values

`PlayActorSound` accepts a nonblank editor name without embedded nulls and
an unsigned usage mask. It requests one-shot playback. A detected looping
envelope is stopped and rejected. Use a non-looping descriptor. Persistent
loops need a plugin-owned playback lifetime and cleanup before unload.
`ActorSoundStatus.Valid` and `Playing` describe the immediate result.
Playback may start later. The handle stays native.

Dialogue initiation, furniture placement, mount placement and actions preserve
the engine's boolean result. Other commands wrapping void methods acknowledge
dispatch unless they explicitly read back state. Observe subsequent frames
to verify AI behavior and animation completion.

## Verification

The [native fixture](../native/src/tests/actor_dialogue/main.cpp) checks routing,
invalid states and engine results. The [SDK tests](../tests/dotnet/F4Forge.Net.Tests/ChannelTests.ActorDialogue.cs)
exercise scoped forms, Unicode, nullable inputs and numeric validation.

`ActorDialogue.*` reads player speech state and optionally a prepared NPC.
`ActorDialogueChanges.*` requires a disposable game session. Set
`F4FORGE_TEST_DISPOSABLE_ACTOR` to a loaded NPC and choose a single scenario
with `F4FORGE_TEST_DIALOGUE_SCENARIO`. Unselected scenarios skip. Use hex form
IDs without a prefix. Reload a clean fixture between scenarios.

| Scenario | Required setup |
| --- | --- |
| `start` | An available partner in `F4FORGE_TEST_DIALOGUE_TARGET`. |
| `end` | An active NPC dialogue package. |
| `speech`, `timer` | A speaking NPC in dialogue with the player. The timer scenario needs positive remaining time. |
| `package` | A persistent PACK in `F4FORGE_TEST_PACKAGE`. |
| `idle`, `flee` | An active NPC near the player. |
| `interrupt` | An active run-once package. |
| `furniture` | A free NPC and a loaded chair or bed with marker zero in `F4FORGE_TEST_FURNITURE`. |
| `rise`, `stop` | A seated NPC or an actor already interacting, respectively. |
| `mount` | An existing mount relationship. |
| `action` | An AACT that accepts no target in `F4FORGE_TEST_ACTION`. |
| `sound` | A one-shot sound editor name in `F4FORGE_TEST_SOUND`. |
| `flags` | A disposable NPC. The test registers cleanup for both flags. |
| `cannibal` | A loaded dead target in `F4FORGE_TEST_DIALOGUE_TARGET`. |
| `feed` | A living target in `F4FORGE_TEST_DIALOGUE_TARGET` occupying `F4FORGE_TEST_FURNITURE`. |

Game integration remains unverified. Check dialogue interruption, audio,
the voice update phase, movement and package recovery in the prepared session.
