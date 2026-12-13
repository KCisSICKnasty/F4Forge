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
    public void FactionAndCombatStyleResultsUseTheCallingScope()
    {
        var actor = CreateActor(_channel);
        var objects = new GameObjects(_channel);
        var faction = Definition(_channel, "FACT");
        var style = Definition(_channel, "CSTY");
        FormSnapshot? tracking = null;
        using var crime = _channel.Register<JsonElement, FormSnapshot?>("actors.get_crime_tracking_faction",
            _ => tracking);
        using var combat = _channel.Register<JsonElement, FormSnapshot>("actors.get_combat_style", _ => style.Snapshot);
        using var member = _channel.Register<JsonElement, bool>("actors.is_in_faction", args =>
            args.GetProperty("factionFormId").GetUInt32() == faction.FormId &&
            args.GetProperty("factionSession").GetUInt64() == faction.Session);

        Assert.Null(objects.Query(new GetActorCrimeTrackingFaction(actor)));
        tracking = faction.Snapshot;
        var resolved = Assert.IsType<Faction>(objects.Query(new GetActorCrimeTrackingFaction(actor)));
        Assert.Same(_channel, resolved.Messages);
        Assert.True(_channel.Query(new IsActorInFaction(actor, resolved)));
        var result = Assert.IsType<CombatStyle>(objects.Query(new GetActorCombatStyle(actor)));
        Assert.Equal(style.Snapshot, result.Snapshot);
        Assert.Throws<InvalidCastException>(() => faction.As<CombatStyle>());
        Assert.Throws<InvalidCastException>(() => actor.As<Faction>());
    }

    [Fact]
    public void CrimeGoldKeepsUnsignedTotalsAndSignedChanges()
    {
        var actor = CreateActor(_channel);
        var faction = Definition(_channel, "FACT").As<Faction>();
        using var read = _channel.Register<JsonElement, uint>("actors.get_crime_gold", _ => uint.MaxValue);
        using var set = _channel.Register<JsonElement, bool>("actors.set_crime_gold", args =>
            args.GetProperty("violent").GetBoolean() && args.GetProperty("amount").GetUInt32() == uint.MaxValue);
        using var modify = _channel.Register<JsonElement, uint>("actors.modify_crime_gold", args =>
        {
            Assert.False(args.GetProperty("violent").GetBoolean());
            Assert.Equal(int.MinValue, args.GetProperty("delta").GetInt32());
            return uint.MaxValue;
        });
        using var remove = _channel.Register<JsonElement, bool>("actors.remove_crime_gold", args =>
            args.GetProperty("amount").GetInt32() == -3);

        Assert.True(_channel.Execute(new SetActorCrimeGold(actor, faction, true, uint.MaxValue)));
        Assert.Equal(uint.MaxValue, _channel.Query(new GetActorCrimeGold(actor, faction)));
        Assert.Equal(uint.MaxValue, _channel.Execute(new ModifyActorCrimeGold(actor, faction, false, int.MinValue)));
        Assert.True(_channel.Execute(new RemoveActorCrimeGold(actor, faction, false, -3)));
    }

    [Fact]
    public void CrimeCommandsPreserveOwnershipAndSeparateInventoryOptions()
    {
        var actor = CreateActor(_channel);
        var property = CreateActor(_channel, 21);
        var faction = Definition(_channel, "FACT").As<Faction>();
        using var alarm = _channel.Register<JsonElement, bool>("actors.raise_trespass_alarm", args =>
            args.GetProperty("propertyFormId").GetUInt32() == property.FormId &&
            args.GetProperty("ownerFormId").GetUInt32() == faction.FormId &&
            args.GetProperty("crime").GetInt32() == -1);
        using var prison = _channel.Register<JsonElement, bool>("actors.send_to_prison", args =>
            args.GetProperty("removeItems").GetBoolean() && !args.GetProperty("realJail").GetBoolean());
        using var fine = _channel.Register<JsonElement, bool>("actors.pay_fine", args =>
            !args.GetProperty("moveToMarker").GetBoolean() && args.GetProperty("removeStolenItems").GetBoolean());
        using var serve = _channel.Register<JsonElement, bool>("actors.serve_prison_time", args =>
            args.GetProperty("formId").GetUInt32() == actor.FormId);

        Assert.True(_channel.Execute(new RaiseActorTrespassAlarm(actor, property, faction, -1)));
        Assert.True(_channel.Execute(new SendActorToPrison(actor, faction, true, false)));
        Assert.True(_channel.Execute(new PayActorFine(actor, faction, false, true)));
        Assert.True(_channel.Execute(new ServeActorPrisonTime(actor)));
    }

    [Fact]
    public void DetectionReturnsASnapshotAndGroupQueriesReturnOnlyPredicates()
    {
        var actor = CreateActor(_channel);
        var target = CreateActor(_channel, 21);
        var expected = new ActorDetection(-1000, 5, 2, new Position(1, -2, 3), false, true, true);
        bool MatchesTarget(JsonElement args) =>
            args.GetProperty("targetFormId").GetUInt32() == target.FormId &&
            args.GetProperty("targetSession").GetUInt64() == target.Session;

        using var valid = _channel.Register<JsonElement, bool>("actors.is_valid_target", MatchesTarget);
        using var hostile = _channel.Register<JsonElement, bool>("actors.is_hostile_to", MatchesTarget);
        using var group = _channel.Register<JsonElement, bool>("actors.has_combat_group", _ => true);
        using var shared = _channel.Register<JsonElement, bool>("actors.shares_combat_group", MatchesTarget);
        using var force = _channel.Register<JsonElement, bool>("actors.force_detection", args =>
            MatchesTarget(args) && args.GetProperty("forceLineOfSight").GetBoolean() &&
            args.GetProperty("time").GetSingle() == 0.5f);
        using var calculate = _channel.Register<JsonElement, ActorDetection>("actors.calculate_detection", args =>
        {
            Assert.True(MatchesTarget(args));
            return expected;
        });

        Assert.True(_channel.Query(new IsValidActorTarget(actor, target)));
        Assert.True(_channel.Query(new IsActorHostileTo(actor, target)));
        Assert.True(_channel.Query(new HasActorCombatGroup(actor)));
        Assert.True(_channel.Query(new DoActorsShareCombatGroup(actor, target)));
        Assert.True(_channel.Execute(new ForceActorDetection(actor, target, true, 0.5f)));
        Assert.Equal(expected, _channel.Execute(new CalculateActorDetection(actor, target)));
    }

    [Fact]
    public void InvalidSocialArgumentsFailBeforeDispatch()
    {
        var actor = CreateActor(_channel);
        var target = CreateActor(_channel, 21);
        var foreign = CreateActor(new NativeChannel(_channelBinding), 22);
        var stale = Definition(_channel, "FACT", 8).As<Faction>();
        Assert.Throws<ArgumentException>(() => _channel.Query(new IsActorInFaction(actor, stale)));
        Assert.Throws<ArgumentException>(() => _channel.Query(new IsActorHostileTo(actor, foreign)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new CalculateActorDetection(actor, actor)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new RaiseActorTrespassAlarm(actor, target, actor, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new ForceActorDetection(actor, target, false, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new ForceActorDetection(actor, target, false, float.NaN)));
    }
}
