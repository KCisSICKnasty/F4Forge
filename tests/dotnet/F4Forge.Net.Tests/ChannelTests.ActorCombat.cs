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
    public void CombatPreservesAttackCodesAndEffectiveFlags()
    {
        var actor = CreateActor(_channel, 21);
        using var uses = _channel.Register<JsonElement, bool>("actors.uses_attack_percents", _ => false);
        using var percent = _channel.Register<JsonElement, byte>("actors.get_power_attack_percent", args =>
        {
            Assert.Equal(actor.FormId, args.GetProperty("formId").GetUInt32());
            Assert.Equal(actor.Session, args.GetProperty("session").GetUInt64());
            Assert.Equal(int.MinValue, args.GetProperty("attackTypeCode").GetInt32());
            return byte.MaxValue;
        });
        using var attacked = _channel.Register<JsonElement, bool>("actors.set_been_attacked", args =>
        {
            Assert.True(args.GetProperty("attacked").GetBoolean());
            return false;
        });
        using var clear = _channel.Register<JsonElement, bool>("actors.clear_attack_states", _ => true);
        using var exit = _channel.Register<JsonElement, bool>("actors.exit_cover", _ => true);
        using var stop = _channel.Register<JsonElement, bool>("actors.stop_combat", _ => false);
        using var cooldown = _channel.Register<JsonElement, bool>("actors.start_power_attack_cooldown", _ => false);

        Assert.False(_channel.Query(new DoesActorUseAttackPercents(actor)));
        Assert.Equal(byte.MaxValue, _channel.Query(new GetActorPowerAttackPercent(actor, int.MinValue)));
        Assert.False(_channel.Execute(new SetActorBeenAttacked(actor, true)));
        Assert.True(_channel.Execute(new ClearActorAttackStates(actor)));
        Assert.True(_channel.Execute(new ExitActorCover(actor)));
        Assert.False(_channel.Execute(new StopActorCombat(actor)));
        Assert.False(_channel.Execute(new StartActorPowerAttackCooldown(actor)));
    }

    [Fact]
    public void LifeStateCommandsSendExpectedStateAndExplicitResurrectionOptions()
    {
        var actor = CreateActor(_channel, 21);
        using var read = _channel.Register<JsonElement, int>("actors.get_life_state", _ => 8);
        using var change = _channel.Register<JsonElement, int>("actors.set_life_state", args =>
        {
            Assert.Equal(6, args.GetProperty("expected").GetInt32());
            Assert.Equal(0, args.GetProperty("state").GetInt32());
            return 6;
        });
        using var restore = _channel.Register<JsonElement, int>("actors.resurrect", args =>
        {
            Assert.False(args.GetProperty("resetInventory").GetBoolean());
            Assert.True(args.GetProperty("attach3D").GetBoolean());
            return 0;
        });

        Assert.Equal(ActorLifeState.Bleedout, _channel.Query(new GetActorLifeState(actor)));
        var command = new SetActorLifeState(actor, ActorLifeState.Restrained, ActorLifeState.Alive);
        Assert.Equal(ActorLifeState.Restrained, _channel.Execute(command));
        Assert.Equal(ActorLifeState.Alive, _channel.Execute(new ResurrectActor(actor, false, true)));
    }

    [Fact]
    public void DeathRequestsDistinguishQueuedAndCompletedWork()
    {
        var actor = CreateActor(_channel, 21);
        var attacker = CreateActor(_channel);
        using var request = _channel.Register<JsonElement, ActorDeathStatus>("actors.request_death", args =>
        {
            Assert.Equal(attacker.FormId, args.GetProperty("attackerFormId").GetUInt32());
            Assert.Equal(attacker.Session, args.GetProperty("attackerSession").GetUInt64());
            Assert.Equal(1.25f, args.GetProperty("damage").GetSingle());
            Assert.False(args.GetProperty("sendEvent").GetBoolean());
            Assert.True(args.GetProperty("ragdollInstant").GetBoolean());
            return new ActorDeathStatus(ActorLifeState.Alive, true);
        });
        using var health = _channel.Register<JsonElement, ActorDeathStatus>("actors.handle_health_damage", args =>
        {
            Assert.Equal(JsonValueKind.Null, args.GetProperty("attackerFormId").ValueKind);
            Assert.Equal(JsonValueKind.Null, args.GetProperty("attackerSession").ValueKind);
            Assert.Equal(0f, args.GetProperty("damage").GetSingle());
            return new ActorDeathStatus(ActorLifeState.Dead, false);
        });

        var queued = _channel.Execute(new RequestActorDeath(actor, attacker, 1.25f, false, true));
        Assert.Equal(new ActorDeathStatus(ActorLifeState.Alive, true), queued);
        var completed = _channel.Execute(new HandleActorHealthDamage(actor, null, 0));
        Assert.Equal(new ActorDeathStatus(ActorLifeState.Dead, false), completed);
    }

    [Fact]
    public void CombatRejectsInvalidSourcesDamageAndTransitionsBeforeDispatch()
    {
        var actor = CreateActor(_channel, 21);
        var foreign = CreateActor(new NativeChannel(_channelBinding));
        var stale = new Form(_channel, actor.Snapshot with { FormId = 22, Session = 8 }).As<Actor>();
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetActorLifeState(foreign)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new RequestActorDeath(actor, foreign, 1)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new HandleActorHealthDamage(actor, stale, 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new RequestActorDeath(actor, null, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new HandleActorHealthDamage(actor, null, float.NaN)));
        Assert.Throws<ArgumentException>(() =>
            _channel.Execute(new SetActorLifeState(actor, ActorLifeState.Alive, ActorLifeState.Dead)));
        Assert.Throws<ArgumentException>(() =>
            _channel.Execute(new SetActorLifeState(actor, ActorLifeState.Restrained, ActorLifeState.Unconscious)));
        Assert.Throws<ArgumentException>(() =>
            _channel.Execute(new SetActorLifeState(actor, (ActorLifeState)99, ActorLifeState.Alive)));
    }
}
