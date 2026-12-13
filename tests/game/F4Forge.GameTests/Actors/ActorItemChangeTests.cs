using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Inventory;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorItemChanges")]
public sealed class ActorItemChangeTests
{
    [GameTest]
    [Covers(typeof(DropActorItems)), CoversNative("RE::Actor::DropObject")]
    [Covers(typeof(PickUpActorObject)), CoversNative("RE::Actor::PickUpObject")]
    [Covers(typeof(PlayActorPickUpSound)), CoversNative("RE::Actor::PlayPickUpSound")]
    public void SelectedStacksDropAndReturnToTheSameInventory(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "drop");
        var item = SocialFixture.Resolve<Form>(test, "F4FORGE_TEST_DROP_ITEM");
        var stacks = test.Messages.Query(new GetInventoryItemStacks(actor, item))
            .Where(stack => !stack.Equipped && !stack.QuestItem)
            .Take(2)
            .ToArray();
        test.Assert.Equal(2, stacks.Length);
        var selection = stacks.Select(stack => InventoryItemInstance.Of(actor, stack)).ToArray();
        var totals = new GetInventoryItemTotals(actor, item);
        var original = test.Messages.Query(totals).Count;
        var count = checked((int)(stacks[0].Count + stacks[1].Count));
        var position = test.Messages.Query(new GetReferenceSnapshot(actor)).Position;
        var drop = new DropActorItems(actor, selection, count, position, new Position(0, 0, 0));
        var id = test.Assert.HasValue(test.Messages.Execute(drop));
        var reference = test.Assert.NotNull(test.Objects.Query(new FormById<Reference>(id)));
        test.Assert.Equal(item.FormId, test.Messages.Query(new GetReferenceSnapshot(reference)).BaseFormId);
        test.Assert.Equal(original - (uint)count, test.Messages.Query(totals).Count);
        test.Assert.True(test.Messages.Execute(new PlayActorPickUpSound(actor, item, true, false)));
        test.Assert.True(test.Messages.Execute(new PickUpActorObject(actor, reference, count)));
        test.Assert.Equal(original, test.Messages.Query(totals).Count);
    }

    [GameTest]
    [Covers(typeof(DrinkActorPotion)), CoversNative("RE::Actor::DrinkPotion")]
    public void PotionConsumptionReducesTheSelectedInventory(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "potion");
        var potion = SocialFixture.Resolve<MagicItem>(test, "F4FORGE_TEST_POTION");
        var stacks = test.Messages.Query(new GetInventoryItemStacks(actor, potion));
        var stack = test.Assert.NotNull(stacks.FirstOrDefault(value => !value.QuestItem));
        var totals = new GetInventoryItemTotals(actor, potion);
        var original = test.Messages.Query(totals).Count;
        test.Assert.True(test.Messages.Execute(new DrinkActorPotion(InventoryItemInstance.Of(actor, stack))));
        test.Assert.Equal(original - 1, test.Messages.Query(totals).Count);
    }

    [GameTest]
    [Covers(typeof(UnequipActorObject)), CoversNative("RE::Actor::UnequipObject")]
    public void ActorUnequipsTheSelectedStack(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "unequip");
        var slot = ActorItemFixture.Slot();
        var item = ActorItemFixture.Equipped(test, actor, slot);
        test.Assert.True(test.Messages.Execute(new UnequipActorObject(item)));
        var after = test.Messages.Query(new GetActorEquippedItem(actor, slot));
        test.Assert.True(after?.ItemFormId != item.ItemFormId);
    }

    [GameTest]
    [Covers(typeof(ResetActor3DWithOptions)), CoversNative("RE::Actor::Reset3D")]
    public void ActorAcceptsQueuedModelAndSkinReset(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "reset");
        var flags = Actor3DUpdateFlag.Model | Actor3DUpdateFlag.Skin;
        test.Assert.True(test.Messages.Execute(new ResetActor3DWithOptions(actor, AdditionalFlags: flags)));
    }

    [GameTest]
    [Covers(typeof(SetActorCurrentAmmo)), CoversNative("RE::Actor::SetCurrentAmmo")]
    [Covers(typeof(SetActorCurrentAmmoCount)), CoversNative("RE::Actor::SetCurrentAmmoCount")]
    [Covers(typeof(UseActorAmmo)), CoversNative("RE::Actor::UseAmmo")]
    [Covers(typeof(ReloadActorWeapon)), CoversNative("RE::Actor::ReloadWeapon")]
    public void CurrentItemKeepsItsAmmunitionDefinition(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "ammo");
        var slot = ActorItemFixture.Slot();
        var item = ActorItemFixture.Equipped(test, actor, slot);
        var current = new GetActorCurrentAmmo(actor, slot);
        var ammo = test.Assert.NotNull(test.Objects.Query(current));
        test.Assert.True(test.Messages.Execute(new SetActorCurrentAmmo(item, slot, ammo)));
        test.Assert.True(test.Messages.Execute(new SetActorCurrentAmmoCount(item, slot, 1)));
        test.Messages.Execute(new UseActorAmmo(item, slot, 1));
        test.Messages.Execute(new ReloadActorWeapon(ActorItemFixture.Equipped(test, actor, slot), slot));
        test.Assert.Equal(ammo.FormId, test.Assert.NotNull(test.Objects.Query(current)).FormId);
    }

    [GameTest]
    [Covers(typeof(SetActorHandsDrawn)), CoversNative("RE::Actor::DrawWeaponMagicHands")]
    public void ActorAcceptsDrawRequest(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "draw");
        test.Assert.True(test.Messages.Execute(new SetActorHandsDrawn(actor, true)));
    }

    [GameTest]
    [Covers(typeof(SetActorGunState)), CoversNative("RE::Actor::SetGunState")]
    [Covers(typeof(ReparentActorWeapon)), CoversNative("RE::Actor::DoReparentWeapon")]
    public void DrawnModelStaysInTheSameSlot(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "model");
        var slot = ActorItemFixture.Slot();
        var item = ActorItemFixture.Equipped(test, actor, slot);
        test.Assert.True(test.Messages.Execute(new SetActorGunState(actor, ActorGunState.Relaxed)));
        test.Assert.True(test.Messages.Execute(new ReparentActorWeapon(item, slot, Drawn: true)));
        test.Assert.Equal(item.ItemFormId, ActorItemFixture.Equipped(test, actor, slot).ItemFormId);
    }

    [GameTest]
    [Covers(typeof(AttachActorArrow)), CoversNative("RE::Actor::AttachArrow")]
    [Covers(typeof(DetachActorArrow)), CoversNative("RE::Actor::DetachArrow")]
    public void AttachmentRoundTripPreservesTheSlot(GameTestContext test)
    {
        var actor = ActorItemFixture.ActorFor(test, "attachment");
        var slot = ActorItemFixture.Slot();
        var item = ActorItemFixture.Equipped(test, actor, slot);
        test.Assert.True(test.Messages.Execute(new AttachActorArrow(item, slot)));
        test.Assert.True(test.Messages.Execute(new DetachActorArrow(item, slot)));
        test.Assert.Equal(item.ItemFormId, ActorItemFixture.Equipped(test, actor, slot).ItemFormId);
    }
}
