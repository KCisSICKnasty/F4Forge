using System.Text.Json;
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Interop;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void DialoguePreservesSpeechStateKeywordScopeAndBothLocationPackages()
    {
        var actor = CreateActor(_channel);
        var target = CreateActor(_channel, 21);
        var objects = new GameObjects(_channel);
        var package = Definition(_channel, "PACK").As<ActorPackage>();
        var second = new Form(_channel, package.Snapshot with { FormId = 43 }).As<ActorPackage>();
        FormSnapshot? keyword = null;
        using var response = _channel.Register<JsonElement, string>("actors.get_response", _ => "Café — 旅人");
        using var archetype = _channel.Register<JsonElement, FormSnapshot?>("actors.get_speaking_archetype",
            _ => keyword);
        using var done = _channel.Register<JsonElement, bool>("actors.is_speaking_done", _ => true);
        using var speaking = _channel.Register<JsonElement, bool>("actors.set_speaking_done",
            args => args.GetProperty("done").GetBoolean());
        using var partner = _channel.Register<JsonElement, bool>("actors.set_in_dialogue_with_player",
            args => args.GetProperty("inDialogue").GetBoolean());
        using var start = _channel.Register<JsonElement, bool>("actors.start_dialogue", args =>
        {
            Assert.Equal(target.FormId, args.GetProperty("targetFormId").GetUInt32());
            Assert.Equal(actor.Session, args.GetProperty("targetSession").GetUInt64());
            if (args.GetProperty("locationPackageFormId").ValueKind == JsonValueKind.Null)
            {
                Assert.Equal(JsonValueKind.Null, args.GetProperty("locationPackageSession").ValueKind);
                Assert.Equal(JsonValueKind.Null, args.GetProperty("secondaryLocationPackageFormId").ValueKind);
                return false;
            }
            Assert.Equal(package.FormId, args.GetProperty("locationPackageFormId").GetUInt32());
            Assert.Equal(second.FormId, args.GetProperty("secondaryLocationPackageFormId").GetUInt32());
            Assert.Equal(actor.Session, args.GetProperty("secondaryLocationPackageSession").GetUInt64());
            return true;
        });
        using var end = _channel.Register<JsonElement, bool>("actors.end_dialogue", _ => true);
        using var timer = _channel.Register<JsonElement, float>("actors.update_voice_timer",
            args => args.GetProperty("force").GetBoolean() ? 0.5f : 1f);

        Assert.Equal("Café — 旅人", _channel.Query(new GetActorResponse(actor)));
        Assert.Null(objects.Query(new GetActorSpeakingArchetype(actor)));
        keyword = Definition(_channel, "KYWD").Snapshot;
        var value = Assert.IsType<Keyword>(objects.Query(new GetActorSpeakingArchetype(actor)));
        Assert.Same(_channel, value.Messages);
        Assert.True(_channel.Query(new IsActorSpeakingDone(actor)));
        Assert.False(_channel.Execute(new StartActorDialogue(actor, target)));
        Assert.True(_channel.Execute(new StartActorDialogue(actor, target, package, second)));
        Assert.True(_channel.Execute(new SetActorInDialogueWithPlayer(actor, true)));
        Assert.False(_channel.Execute(new SetActorSpeakingDone(actor, false)));
        Assert.Equal(0.5f, _channel.Execute(new UpdateActorVoiceTimer(actor, true)));
        Assert.True(_channel.Execute(new EndActorDialogue(actor)));
    }

    [Fact]
    public void PackagesPreserveIndependentFlagsTargetsAndDistances()
    {
        var actor = CreateActor(_channel);
        var source = CreateActor(_channel, 21);
        var destination = CreateActor(_channel, 22);
        var package = Definition(_channel, "PACK").As<ActorPackage>();
        var cell = Definition(_channel, "CELL").As<Cell>();
        using var assign = _channel.Register<JsonElement, bool>("actors.assign_package", args =>
            args.GetProperty("packageFormId").GetUInt32() == package.FormId &&
            args.GetProperty("temporary").GetBoolean() && !args.GetProperty("created").GetBoolean() &&
            args.GetProperty("allowFromFurniture").GetBoolean());
        using var interrupt = _channel.Register<JsonElement, bool>("actors.end_interrupt_package",
            args => args.GetProperty("notRunOnceDialogue").GetBoolean());
        using var idle = _channel.Register<JsonElement, bool>("actors.start_do_nothing_package", _ => true);
        using var rise = _channel.Register<JsonElement, bool>("actors.start_get_up_package", _ => true);
        using var flee = _channel.Register<JsonElement, bool>("actors.start_flee", args =>
        {
            Assert.Equal(source.FormId, args.GetProperty("fleeFromFormId").GetUInt32());
            Assert.Equal(cell.FormId, args.GetProperty("destinationCellFormId").GetUInt32());
            Assert.Equal(destination.FormId, args.GetProperty("destinationFormId").GetUInt32());
            Assert.Equal(12.5f, args.GetProperty("fromDistance").GetSingle());
            Assert.Equal(50f, args.GetProperty("toDistance").GetSingle());
            return args.GetProperty("runOnce").GetBoolean() && !args.GetProperty("knows").GetBoolean() &&
                args.GetProperty("combatMode").GetBoolean();
        });

        Assert.True(_channel.Execute(new AssignActorPackage(actor, package, true, false, true)));
        Assert.True(_channel.Execute(new EndActorInterruptPackage(actor, true)));
        Assert.True(_channel.Execute(new StartActorDoNothingPackage(actor)));
        Assert.True(_channel.Execute(new StartActorGetUpPackage(actor)));
        Assert.True(_channel.Execute(new StartActorFlee(actor, source, true, false, true, 12.5f, 50, cell, destination)));
    }

    [Fact]
    public void FurnitureActionsAndSoundPreserveEngineResults()
    {
        var actor = CreateActor(_channel);
        var action = Definition(_channel, "AACT").As<ActorAction>();
        var furniture = new Form(_channel, new FormSnapshot(51, 7, "REFR", "", "", true, false, false)).As<Reference>();
        using var place = _channel.Register<JsonElement, bool>("actors.place_in_furniture", args =>
            args.GetProperty("furnitureFormId").GetUInt32() == furniture.FormId &&
            args.GetProperty("markerIndex").GetUInt32() == 3);
        using var mount = _channel.Register<JsonElement, bool>("actors.place_on_mount", _ => false);
        using var stop = _channel.Register<JsonElement, bool>("actors.stop_interaction", args =>
            args.GetProperty("instance").GetBoolean() && !args.GetProperty("moveActor").GetBoolean() &&
            args.GetProperty("update3D").GetBoolean());
        using var perform = _channel.Register<JsonElement, bool>("actors.perform_action", args =>
            args.GetProperty("actionFormId").GetUInt32() == action.FormId &&
            args.GetProperty("targetFormId").ValueKind == JsonValueKind.Null);
        using var sound = _channel.Register<JsonElement, ActorSoundStatus>("actors.play_sound", args =>
        {
            Assert.Equal("Chime", args.GetProperty("editorName").GetString());
            Assert.Equal(uint.MaxValue, args.GetProperty("usageFlags").GetUInt32());
            return new ActorSoundStatus(true, false);
        });

        Assert.True(_channel.Execute(new PlaceActorInFurniture(actor, furniture, 3)));
        Assert.False(_channel.Execute(new PlaceActorOnMount(actor)));
        Assert.True(_channel.Execute(new StopActorInteraction(actor, true, false, true)));
        Assert.True(_channel.Execute(new PerformActorAction(actor, action)));
        var status = _channel.Execute(new PlayActorSound(actor, "Chime", uint.MaxValue));
        Assert.True(status.Valid);
        Assert.False(status.Playing);
    }

    [Fact]
    public void FeedingFlagsAreReadBackIndependentlyOfPackageRequests()
    {
        var actor = CreateActor(_channel);
        var target = CreateActor(_channel, 21);
        using var cannibal = _channel.Register<JsonElement, bool>("actors.set_cannibal", _ => false);
        using var vampire = _channel.Register<JsonElement, bool>("actors.set_vampire_feed", _ => false);
        using var consume = _channel.Register<JsonElement, bool>("actors.start_cannibal_package", args =>
            args.GetProperty("targetFormId").GetUInt32() == target.FormId);
        using var feed = _channel.Register<JsonElement, bool>("actors.start_vampire_feed_package", args =>
            args.GetProperty("targetFormId").GetUInt32() == target.FormId &&
            args.GetProperty("furnitureFormId").ValueKind == JsonValueKind.Null);

        Assert.False(_channel.Execute(new SetActorCannibal(actor, true)));
        Assert.False(_channel.Execute(new SetActorVampireFeed(actor, true)));
        Assert.True(_channel.Execute(new StartActorCannibalPackage(actor, target)));
        Assert.True(_channel.Execute(new StartActorVampireFeedPackage(actor, target)));
    }

    [Fact]
    public void DialogueRejectsForeignStaleOrInvalidArgumentsBeforeDispatch()
    {
        var actor = CreateActor(_channel);
        var other = CreateActor(_channel, 21);
        var foreign = CreateActor(new NativeChannel(_channelBinding), 22);
        var stale = Definition(_channel, "PACK", 8).As<ActorPackage>();
        Assert.Throws<InvalidCastException>(() => actor.As<ActorPackage>());
        Assert.Throws<InvalidCastException>(() => stale.As<Cell>());
        Assert.Throws<InvalidCastException>(() => stale.As<ActorAction>());
        Assert.Throws<ArgumentException>(() => _channel.Execute(new StartActorDialogue(actor, actor)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new StartActorDialogue(actor, foreign)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new StartActorDialogue(actor, other, null, stale)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new PlaceActorInFurniture(actor, other, 0)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new PlayActorSound(actor, "bad\0name")));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new StartActorFlee(actor, other, true, true, false, float.NaN, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new StartActorFlee(actor, other, true, true, false, 0, -1)));
    }
}
