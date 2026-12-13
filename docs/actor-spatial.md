# Actor position, sight and appearance

Run these operations on the game thread with a scoped actor from the current
session. Each route resolves a live reference and checks its base definition.
Angles and coordinates pass through in engine units. No conversion is applied.

```csharp
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;

var objects = new GameObjects(context.Messages);
var player = objects.Query(new GetPlayer());
if (player is not null)
{
    var eyes = context.Messages.Query(new GetActorEyeVector(player, IncludeCameraOffset: true));
    var head = context.Messages.Query(new GetActorLineOfSightPosition(player, ActorLineOfSightLocation.Head));
    bool nearby = context.Messages.Query(new IsActorAtPoint(player, head, 150, AlwaysTestHeight: true));
    Actor? currentMount = objects.Query(new GetActorMount(player));
}
```

## Contracts

| SDK operation | Result | Channel route | RE::Actor method |
| --- | --- | --- | --- |
| `GetActorHeading` | `float` | `actors.get_heading` | `GetHeading` |
| `GetActorEyeHeading` | `float` | `actors.get_eye_heading` | `GetEyeHeading` |
| `GetActorEyeAngles` | `ActorEyeAngles` | `actors.get_eye_angles` | `GetEyeAngles` |
| `GetActorEyeVector` | `ActorEyeVector` | `actors.get_eye_vector` | `GetEyeVector` |
| `GetActorCurrentEyeLevel` | `float` | `actors.get_current_eye_level` | `GetCurrentEyeLevel` |
| `GetActorAimVector` | `Direction` | `actors.get_aim_vector` | `GetAimVector` |
| `GetActorLineOfSightPosition` | `Position` | `actors.get_line_of_sight_position` | `CalculateLOSLocation` |
| `IsActorAtPoint` | `bool` | `actors.is_at_point` | `IsAtPoint` |
| `GetActorAlpha` | `float` | `actors.get_alpha` | `GetAlpha` |
| `GetActor3DUpdateFlag` | `bool` | `actors.get_3d_update_flag` | `Get3DUpdateFlag` |
| `GetActorBodyPartData` | `BodyPartData?` | `actors.get_body_part_data` | `GetBodyPartData` |
| `GetActorMount` | `Actor?` | `actors.get_mount` | `GetMountHandle` |
| `GetActorLastRiddenMount` | `Actor?` | `actors.get_last_ridden_mount` | `QLastRiddenMount` |
| `SetActorHeading` | `bool` | `actors.set_heading` | `SetHeading` |
| `SetActorSneaking` | `bool` | `actors.set_sneaking` | `SetSneaking` |
| `SetActorAlpha` | `bool` | `actors.set_alpha` | `SetAlpha` |
| `SetActorRefraction` | `bool` | `actors.set_refraction` | `SetRefraction` |
| `SetActorPosition` | `bool` | `actors.set_position` | `SetPosition` |
| `SetActorLastRiddenMount` | `bool` | `actors.set_last_ridden_mount` | `SetLastRiddenMount` |
| `SetActorStartingPosition` | `bool` | `actors.set_starting_position` | `SetActorStartingPosition` |

Use `GameObjects.Query` for the typed body part and mount results. The underlying
message queries return optional form snapshots. A missing or deleted target yields
null. Setting the last mount requires a different actor in the same scope and
session. Pass null to clear it. This operation does not mount the actor.

- Eye vectors, aim vectors, line-of-sight samples, opacity reads and writes, and
  refraction changes require loaded actor 3D. The flag query checks a single
  `Actor3DUpdateFlag` and rejects combinations.
- Coordinates, headings and effect values must be finite. The radius must be
  nonnegative. Opacity ranges from zero to one. The position command defaults
  to updating the character controller.
- `SetActorSneaking` preserves the engine's return value. The other commands
  acknowledge a completed native call with true. An actor can ignore an operation,
  including the base implementation of `SetLastRiddenMount`. Read the result back
  when the effect matters. `SetActorStartingPosition` takes no coordinates.

## Verification

Standalone tests exercise the [native routes](../native/src/tests/actor_spatial/main.cpp)
and [managed contracts](../tests/dotnet/F4Forge.Net.Tests/ChannelTests.ActorSpatial.cs).
The in-game runner supports separate filters.

- `ActorSpatial.*` reads the player's state without changing it.
- `ActorSpatialChanges.*` performs writes. Use a disposable game session.
  Tests register cleanup for player position, heading, opacity, sneaking and
  last mount. Refraction and starting position have no matching recovery queries.
  That test skips unless `F4FORGE_TEST_DISPOSABLE_ACTOR` identifies a loaded
  disposable NPC reference in hexadecimal without a prefix. Reload a clean
  fixture afterwards.

The checklist records implementation. Game execution, angle conventions,
subclass-specific effects and persistence across frames still require verification.
