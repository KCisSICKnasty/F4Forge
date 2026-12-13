using System.Text.Json;
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Interop;
using F4Forge.Net.Inventory;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void SlotQueriesPreserveModifiedStacksAndNullableResults()
    {
        var actor = CreateActor(_channel);
        var ammo = Definition(_channel, "AMMO");
        var stack = new InventoryItemSnapshot(50, 7, 1, true, [new ObjectModSlot(91, 2, 1, false)],
            ulong.MaxValue, "Modified", false, 42, 2.5f, null);
        using var equipment = _channel.Register<JsonElement, ActorEquippedItem?>("actors.get_equipped_item",
            args => args.GetProperty("equipIndex").GetUInt32() == 2 ? new ActorEquippedItem(50, true, stack) : null);
        using var current = _channel.Register<JsonElement, FormSnapshot?>("actors.get_current_ammo",
            args => args.GetProperty("equipIndex").GetUInt32() == 2 ? ammo.Snapshot : null);
        using var location = _channel.Register<JsonElement, Position?>("actors.get_current_fire_location",
            args => args.GetProperty("equipIndex").GetUInt32() == 2 ? new Position(1, 2, -3) : null);

        var objects = new GameObjects(_channel);
        var result = Assert.IsType<ActorEquippedItem>(_channel.Query(new GetActorEquippedItem(actor, 2)));
        Assert.True(result.HasInstanceData);
        var copy = Assert.IsType<InventoryItemSnapshot>(result.Stack);
        Assert.Equal(stack.Fingerprint, copy.Fingerprint);
        Assert.Equal(stack.StackIndex, copy.StackIndex);
        Assert.Equal(stack.Mods[0], Assert.Single(copy.Mods));
        Assert.Equal(ammo.Snapshot, Assert.IsType<Ammo>(objects.Query(new GetActorCurrentAmmo(actor, 2))).Snapshot);
        Assert.Equal(new Position(1, 2, -3), _channel.Query(new GetActorCurrentFireLocation(actor, 2)));
        Assert.Null(_channel.Query(new GetActorEquippedItem(actor, 1)));
        Assert.Null(objects.Query(new GetActorCurrentAmmo(actor, 1)));
        Assert.Null(_channel.Query(new GetActorCurrentFireLocation(actor, 1)));
    }

    [Fact]
    public void ItemActionsKeepReferenceAndStackIdentitiesSeparate()
    {
        var actor = CreateActor(_channel);
        var item = Definition(_channel, "ALCH");
        var stack = new InventoryItemInstance(actor, 42, 3, 900);
        var world = new Form(_channel, new FormSnapshot(50, 7, "REFR", "", "", true, false, false)).As<Reference>();
        using var has = _channel.Register<JsonElement, ActorObjectMatch>("actors.has_objects", args =>
        {
            Assert.Equal(uint.MaxValue, args.GetProperty("id").GetUInt32());
            Assert.Equal(item.Session, args.GetProperty("itemSession").GetUInt64());
            Assert.Equal((int)PackageObjectType.Alchemy, args.GetProperty("objectType").GetInt32());
            return new ActorObjectMatch(true, PackageObjectType.Food);
        });
        using var pickup = _channel.Register<JsonElement, bool>("actors.pick_up_object", args =>
            args.GetProperty("targetFormId").GetUInt32() == world.FormId &&
            args.GetProperty("targetSession").GetUInt64() == world.Session &&
            args.GetProperty("count").GetInt32() == 2 && args.GetProperty("playSounds").GetBoolean());
        using var sound = _channel.Register<JsonElement, bool>("actors.play_pick_up_sound", args =>
            args.GetProperty("pickUp").GetBoolean() && !args.GetProperty("use").GetBoolean());
        using var drink = _channel.Register<JsonElement, bool>("actors.drink_potion", args =>
            args.GetProperty("stackIndex").GetUInt32() == 3);
        using var unequip = _channel.Register<JsonElement, bool>("actors.unequip_object", args =>
            args.GetProperty("fingerprint").GetUInt64() == 900 && args.GetProperty("playSounds").GetBoolean());

        var match = _channel.Query(new HasActorObjects(actor, item, PackageObjectType.Alchemy, 2, uint.MaxValue));
        Assert.Equal(new ActorObjectMatch(true, PackageObjectType.Food), match);
        Assert.True(_channel.Execute(new PickUpActorObject(actor, world, 2, true)));
        Assert.True(_channel.Execute(new PlayActorPickUpSound(actor, item, true, false)));
        Assert.True(_channel.Execute(new DrinkActorPotion(stack)));
        Assert.True(_channel.Execute(new UnequipActorObject(stack, true)));
    }

    [Fact]
    public void SelectedDropAndResetPreserveOrderCoordinatesAndMasks()
    {
        var actor = CreateActor(_channel);
        var stack = new InventoryItemInstance(actor, 42, 3, 900);
        var other = stack with { StackIndex = 0, Fingerprint = 901 };
        using var drop = _channel.Register<JsonElement, uint?>("actors.drop_items", args =>
        {
            var items = args.GetProperty("items");
            Assert.Equal(3u, items[0].GetProperty("stackIndex").GetUInt32());
            Assert.Equal(901ul, items[1].GetProperty("fingerprint").GetUInt64());
            Assert.Equal(-3, args.GetProperty("position").GetProperty("z").GetSingle());
            Assert.Equal(JsonValueKind.Null, args.GetProperty("rotation").ValueKind);
            return 70;
        });
        using var reset = _channel.Register<JsonElement, bool>("actors.reset_3d_with_options", args =>
            args.GetProperty("additionalFlags").GetInt32() == 3 && !args.GetProperty("queueReset").GetBoolean() &&
            args.GetProperty("excludeFlags").GetInt32() == 2048);

        var command = new DropActorItems(actor, [stack, other], 3, new Position(1, 2, -3));
        Assert.Equal(70u, _channel.Execute(command));
        var flags = Actor3DUpdateFlag.Model | Actor3DUpdateFlag.Skin;
        Assert.True(_channel.Execute(new ResetActor3DWithOptions(actor, true, flags, false, Actor3DUpdateFlag.Dismemberment)));
    }

    [Fact]
    public void EquipmentCommandsKeepTheSlotKeyIndependentOfTheStackIndex()
    {
        var actor = CreateActor(_channel);
        var stack = new InventoryItemInstance(actor, 50, 3, ulong.MaxValue);
        var ammo = Definition(_channel, "AMMO").As<Ammo>();

        JsonElement Execute(ICommand<bool> command, string route, bool result = true)
        {
            JsonElement input = default;
            using var registration = _channel.Register<JsonElement, bool>(route, args =>
            {
                input = args.Clone();
                return result;
            });
            Assert.Equal(result, _channel.Execute(command));
            if (command is EquippedItemOperation)
            {
                Assert.Equal(1u, input.GetProperty("equipIndex").GetUInt32());
                Assert.Equal(3u, input.GetProperty("stackIndex").GetUInt32());
                Assert.Equal(ulong.MaxValue, input.GetProperty("fingerprint").GetUInt64());
            }
            return input;
        }

        var select = Execute(new SetActorCurrentAmmo(stack, 1, ammo), "actors.set_current_ammo");
        Assert.Equal(ammo.FormId, select.GetProperty("ammoFormId").GetUInt32());
        Assert.Equal(ammo.Session, select.GetProperty("ammoSession").GetUInt64());
        var count = Execute(new SetActorCurrentAmmoCount(stack, 1, uint.MaxValue), "actors.set_current_ammo_count");
        Assert.Equal(uint.MaxValue, count.GetProperty("count").GetUInt32());
        Execute(new ReloadActorWeapon(stack, 1), "actors.reload_weapon", false);
        Execute(new AttachActorArrow(stack, 1), "actors.attach_arrow");
        Execute(new DetachActorArrow(stack, 1), "actors.detach_arrow");
        var parent = Execute(new ReparentActorWeapon(stack, 1, true), "actors.reparent_weapon");
        Assert.True(parent.GetProperty("drawn").GetBoolean());
        var draw = Execute(new SetActorHandsDrawn(actor, false), "actors.set_hands_drawn");
        Assert.False(draw.GetProperty("draw").GetBoolean());
        var state = Execute(new SetActorGunState(actor, ActorGunState.Relaxed, false), "actors.set_gun_state");
        Assert.False(state.GetProperty("enabled").GetBoolean());
        using var use = _channel.Register<JsonElement, uint>("actors.use_ammo",
            args => args.GetProperty("shotCount").GetUInt32());
        Assert.Equal(uint.MaxValue, _channel.Execute(new UseActorAmmo(stack, 1, uint.MaxValue)));
    }

    [Fact]
    public void InvalidEquipmentAndDropRequestsFailBeforeDispatch()
    {
        var actor = CreateActor(_channel);
        var stack = new InventoryItemInstance(actor, 42, 3, 900);
        var other = stack with { Owner = CreateActor(_channel, 21), StackIndex = 0 };
        var stale = Definition(_channel, "AMMO", 8).As<Ammo>();
        var foreign = Definition(new NativeChannel(_channelBinding), "AMMO").As<Ammo>();
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetActorCurrentAmmo(stack, 0, stale)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetActorCurrentAmmo(stack, 0, foreign)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new PickUpActorObject(actor, actor, 1)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new DropActorItems(actor, [stack, stack], 1)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new DropActorItems(actor, [stack, other], 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new UseActorAmmo(stack, 0, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetActorEquippedItem(actor, uint.MaxValue)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new ReloadActorWeapon(stack, uint.MaxValue)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new ResetActor3DWithOptions(actor, AdditionalFlags: (Actor3DUpdateFlag)4096)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new SetActorGunState(actor, (ActorGunState)9)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new DropActorItems(actor, [stack], 1, Rotation: new Position(float.NaN, 0, 0))));
    }
}
