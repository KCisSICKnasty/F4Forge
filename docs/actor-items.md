# Actor inventory and equipment

Use the game thread and resolve all forms in the same plugin scope and session.
The first four operations are queries. The remaining fifteen are commands.
Use `GameObjects.Query` to resolve the optional `Ammo` definition.

```csharp
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Inventory;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

// actor is a scoped Actor with an active equipment process.
var objects = new GameObjects(context.Messages);
var equipped = context.Messages.Query(new GetActorEquippedItem(actor, 0));
var ammo = objects.Query(new GetActorCurrentAmmo(actor, 0));
if (equipped?.Stack is { } stack)
{
    var current = InventoryItemInstance.Of(actor, stack);
    // Pass current and the same equipment key to commands that require both.
}
```

## Contracts

| SDK operation | Result | Channel route | RE::Actor method |
| --- | --- | --- | --- |
| `GetActorEquippedItem` | `ActorEquippedItem?` | `actors.get_equipped_item` | `GetEquippedItem` |
| `GetActorCurrentAmmo` | `Ammo?` | `actors.get_current_ammo` | `GetCurrentAmmo` |
| `GetActorCurrentFireLocation` | `Position?` | `actors.get_current_fire_location` | `GetCurrentFireLocation` |
| `HasActorObjects` | `ActorObjectMatch` | `actors.has_objects` | `HasObjects` |
| `PickUpActorObject` | `bool` | `actors.pick_up_object` | `PickUpObject` |
| `PlayActorPickUpSound` | `bool` | `actors.play_pick_up_sound` | `PlayPickUpSound` |
| `DrinkActorPotion` | `bool` | `actors.drink_potion` | `DrinkPotion` |
| `UnequipActorObject` | `bool` | `actors.unequip_object` | `UnequipObject` |
| `SetActorHandsDrawn` | `bool` | `actors.set_hands_drawn` | `DrawWeaponMagicHands` |
| `SetActorGunState` | `bool` | `actors.set_gun_state` | `SetGunState` |
| `SetActorCurrentAmmo` | `bool` | `actors.set_current_ammo` | `SetCurrentAmmo` |
| `SetActorCurrentAmmoCount` | `bool` | `actors.set_current_ammo_count` | `SetCurrentAmmoCount` |
| `ReloadActorWeapon` | `bool` | `actors.reload_weapon` | `ReloadWeapon` |
| `UseActorAmmo` | `uint` | `actors.use_ammo` | `UseAmmo` |
| `AttachActorArrow` | `bool` | `actors.attach_arrow` | `AttachArrow` |
| `DetachActorArrow` | `bool` | `actors.detach_arrow` | `DetachArrow` |
| `ReparentActorWeapon` | `bool` | `actors.reparent_weapon` | `DoReparentWeapon` |
| `DropActorItems` | `uint?` | `actors.drop_items` | `DropObject` |
| `ResetActor3DWithOptions` | `bool` | `actors.reset_3d_with_options` | `Reset3D` |

## Item selection and placement

- `HasActorObjects` accepts a bound object definition, package type, positive
  count, unsigned ID and initial match type. It preserves the engine's output
  classification even when the requested count is unavailable.
- Pickup takes a placed, carryable item reference. The count must be positive
  and fit the world stack. A reference without extra count data represents a
  single item. Reading an explicit extra count requires runtime 1.11.240,
  where the value is a 16-bit field following the extra data header.
- Use an exact `InventoryItemInstance` for potion consumption and unequipping.
  The native adapter checks stack position, count, equipped state and ordered
  modifications through the existing inventory fingerprint. `UnequipActorObject`
  calls the actor directly with immediate processing. The existing `UnequipItem`
  uses the equipment manager.
- `DropItem` still drops one stack at the actor. `DropActorItems` accepts a
  nonempty selection of distinct stacks owned by the same actor with one
  base form and shared instance identity. It validates the entire selection
  before passing the indices in caller order. The count is the total across
  selected stacks. Position and rotation are independently optional and use
  engine units. Both commands return the dropped reference ID or null.
- `ResetActor3D` keeps its queued behavior. `ResetActor3DWithOptions` accepts
  combinations of the twelve known update flags for additions and exclusions.
  Immediate processing requires loaded 3D. A successful request does not
  establish that the new scene is already visible.

## Slot identity and scene lifetime

The engine searches for an equipment key. The all-ones key is reserved.
The actor must have an active process with equipment data. An empty slot
returns null. An equipped form may have no unique inventory match, in which
case the result still exposes its form ID and instance-data flag, with a
null `Stack`. Missing ammunition or fire location also yields null. Reading
the location requires loaded 3D.

A stack index identifies a position within the inventory of one base form.
Commands accepting both a stack and equipment key resolve the key on every
call and verify the instance, stack index and fingerprint. Refresh the
descriptor after a change. The SDK never owns an engine object pointer.

Ammunition selection checks the definition again after the write. Reload
and consumption return the engine result. Other boolean commands generally
acknowledge dispatch. Draw changes require a stable drawn or sheathed state.
The state toggle requires a drawn actor. Attachment and detachment require
current ammunition and a loaded biped with a root owned by the actor.
Reparenting also checks the requested draw state. Each call holds a local
reference to the current biped. Nothing caches it across a 3D reset.

## Engine callbacks

On 1.11.240, equipment processing calls `HandleItemEquip`, the armor
transition dispatches `WornArmorChanged` with a transient instance, and the
animation path dispatches `WeaponSwingCallBack` using the slot key. The
existing `ActorEquipChangedEvent` reports a form and stack change. It does
not carry the original instance, animation phase or a unique callback ID.
Keep the three callbacks open until the corresponding engine transitions
can be observed exactly once without invoking the callbacks again.

## Verification

The [native tests](../native/src/tests/actor_items/main.cpp) exercise the
routes with a fixture engine. The [managed tests](../tests/dotnet/F4Forge.Net.Tests/ChannelTests.ActorItems.cs)
check request shapes, scoped identities and result decoding. Runtime behavior
still needs in-game verification.

`ActorItems.*` reads the player’s primary slot and checks the inventory for
a vanilla item. `ActorItemChanges.*` requires a disposable game session and a
loaded NPC reference in `F4FORGE_TEST_DISPOSABLE_ACTOR`. Set
`F4FORGE_TEST_ITEM_SCENARIO` to one scenario below. Unselected tests skip.
Form IDs are hexadecimal without a prefix. The optional equipment key
`F4FORGE_TEST_EQUIP_INDEX` is decimal and defaults to zero.

| Scenario | Fixture and check |
| --- | --- |
| `drop` | Set `F4FORGE_TEST_DROP_ITEM` to an item with two compatible, unequipped nonquest stacks. Check the reference, inventory delta and pickup. |
| `potion` | Set `F4FORGE_TEST_POTION` to a consumable ALCH form in the NPC inventory. Check the resulting count. |
| `unequip` | Use a uniquely matched item without automatic replacement. Check the slot after dispatch. |
| `reset` | Request a queued model and skin reset. Inspect the scene on a later frame. |
| `ammo` | Use a uniquely matched equipped instance with a current ammunition definition. Check the definition after the commands. |
| `draw` | Start with sheathed hands. Observe the draw transition after dispatch. |
| `model` | Start with a stable drawn model. Verify the slot after the state and parenting requests. |
| `attachment` | Use a compatible biped and current ammunition. Verify the slot after attachment and detachment. |

Reload the clean fixture after each scenario. Visual changes, animation
timing, ammunition counts and effects that settle across frames require
additional observation in game.
