using System.Globalization;
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Inventory;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorItems")]
public sealed class ActorItemTests
{
    [GameTest]
    [Covers(typeof(GetActorEquippedItem)), CoversNative("RE::Actor::GetEquippedItem")]
    [Covers(typeof(GetActorCurrentAmmo)), CoversNative("RE::Actor::GetCurrentAmmo")]
    [Covers(typeof(GetActorCurrentFireLocation)), CoversNative("RE::Actor::GetCurrentFireLocation")]
    public void PrimarySlotAgreesWithTheInventory(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var equipped = test.Messages.Query(new GetActorEquippedItem(player, 0));
        var ammo = test.Objects.Query(new GetActorCurrentAmmo(player, 0));
        var location = test.Messages.Query(new GetActorCurrentFireLocation(player, 0));
        if (ammo is not null)
        {
            test.Assert.Equal(player.Session, ammo.Session);
        }
        if (location is { } point)
        {
            test.Assert.True(float.IsFinite(point.X) && float.IsFinite(point.Y) && float.IsFinite(point.Z));
        }
        if (equipped is null)
        {
            test.Assert.Null(location);
            return;
        }
        test.Assert.NotNull(test.Objects.Query(new FormById<Form>(equipped.ItemFormId)));
        if (equipped.Stack is { } stack)
        {
            test.Assert.True(stack.Equipped);
            test.Assert.Equal(equipped.ItemFormId, stack.ItemFormId);
            var item = InventoryItemInstance.Of(player, stack);
            test.Assert.Equal(stack.Fingerprint, test.Messages.Query(new GetInventoryItem(item)).Fingerprint);
        }
    }

    [GameTest]
    [Covers(typeof(HasActorObjects)), CoversNative("RE::Actor::HasObjects")]
    public void ExactObjectCheckAgreesWithStimpakStacks(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var stacks = test.Messages.Query(new GetInventoryItemStacks(player, item));
        var match = test.Messages.Query(new HasActorObjects(player, item, PackageObjectType.None, 1, 0));
        test.Assert.Equal(stacks.Any(stack => stack.Count > 0), match.Found);
    }
}

internal static class ActorItemFixture
{
    public static Actor ActorFor(GameTestContext test, string scenario)
    {
        if (Environment.GetEnvironmentVariable("F4FORGE_TEST_ITEM_SCENARIO") != scenario)
        {
            test.Skip($"Select the isolated {scenario} scenario.");
        }
        return SocialFixture.Npc(test);
    }

    public static uint Slot()
    {
        var configured = Environment.GetEnvironmentVariable("F4FORGE_TEST_EQUIP_INDEX");
        return configured is null ? 0 : uint.Parse(configured, CultureInfo.InvariantCulture);
    }

    public static InventoryItemInstance Equipped(GameTestContext test, Actor actor, uint slot)
    {
        var item = test.Assert.NotNull(test.Messages.Query(new GetActorEquippedItem(actor, slot)));
        var stack = test.Assert.NotNull(item.Stack);
        test.Assert.True(stack.Equipped);
        return InventoryItemInstance.Of(actor, stack);
    }
}
