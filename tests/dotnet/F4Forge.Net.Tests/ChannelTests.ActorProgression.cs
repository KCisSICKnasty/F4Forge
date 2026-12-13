using System.Text.Json;
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    private static Form Definition(IMessageChannel channel, string type, ulong session = 7)
    {
        var snapshot = new FormSnapshot(42, session, type, "Definition", "", false, false, type == "AVIF");
        return new Form(channel, snapshot);
    }

    [Fact]
    public void PerkQueriesAndCommandsPreserveRanksAndVisitOrder()
    {
        var actor = CreateActor(_channel);
        var perk = Definition(_channel, "PERK").As<Perk>();
        byte rank = 0;
        using var add = _channel.Register<JsonElement, bool>("actors.add_perk", args =>
        {
            Assert.Equal(actor.FormId, args.GetProperty("formId").GetUInt32());
            Assert.Equal(perk.FormId, args.GetProperty("perkFormId").GetUInt32());
            Assert.Equal(perk.Session, args.GetProperty("perkSession").GetUInt64());
            rank = args.GetProperty("rank").GetByte();
            return true;
        });
        using var read = _channel.Register<JsonElement, byte>("actors.get_perk_rank", _ => rank);
        using var remove = _channel.Register<JsonElement, bool>("actors.remove_perk", _ =>
        {
            rank = 0;
            return true;
        });
        using var apply = _channel.Register<JsonElement, bool>("actors.apply_perks_from_base", _ => true);
        using var has = _channel.Register<JsonElement, bool>("actors.has_perk_entries",
            args => args.GetProperty("entryPoint").GetByte() == 157);
        var first = new ActorPerkEntry(perk.FormId, actor.Session, 1);
        var second = first with { Index = 0 };
        using var visit = _channel.Register<JsonElement, ActorPerkEntry[]>("actors.get_perk_entries", args =>
        {
            Assert.Equal(157, args.GetProperty("entryPoint").GetInt32());
            return [first, second, first];
        });

        Assert.True(_channel.Execute(new AddActorPerk(actor, perk, 2)));
        Assert.Equal(2, _channel.Query(new GetActorPerkRank(actor, perk)));
        var point = PerkEntryPoint.SetFatigueToAPMult;
        Assert.True(_channel.Query(new HasActorPerkEntries(actor, point)));
        Assert.Equal([first, second, first], _channel.Query(new GetActorPerkEntries(actor, point)));
        Assert.True(_channel.Execute(new RemoveActorPerk(actor, perk)));
        Assert.Equal(0, _channel.Query(new GetActorPerkRank(actor, perk)));
        Assert.True(_channel.Execute(new ApplyActorPerksFromBase(actor)));
    }

    [Fact]
    public void IdleAndCastingUseTypedDefinitionsAndOptionalFailureCodes()
    {
        var actor = CreateActor(_channel);
        var idle = Definition(_channel, "IDLE").As<Idle>();
        var spell = Definition(_channel, "SPEL").As<MagicItem>();
        using var canUse = _channel.Register<JsonElement, bool>("actors.can_use_idle", args =>
            args.GetProperty("idleFormId").GetUInt32() == idle.FormId);
        using var cast = _channel.Register<JsonElement, object>("actors.check_cast", args =>
        {
            Assert.Equal(spell.Session, args.GetProperty("itemSession").GetUInt64());
            Assert.Equal(spell.FormId, args.GetProperty("itemFormId").GetUInt32());
            bool dual = args.GetProperty("dualCast").GetBoolean();
            return new { CanCast = !dual, ReasonCode = dual ? 37 : (int?)null };
        });

        Assert.True(_channel.Query(new CanActorUseIdle(actor, idle)));
        Assert.Equal(new ActorCastResult(true, null), _channel.Query(new CheckActorCast(actor, spell)));
        Assert.Equal(new ActorCastResult(false, 37), _channel.Query(new CheckActorCast(actor, spell, true)));
        Assert.Throws<InvalidCastException>(() => idle.As<MagicItem>());
        Assert.Throws<InvalidCastException>(() => spell.As<Perk>());
    }

    [Fact]
    public void ActorValueOperationsCarrySignedDeltasAndOptionalSources()
    {
        var actor = CreateActor(_channel);
        var value = Definition(_channel, "AVIF").As<ActorValue>();
        var target = CreateActor(_channel, 21);
        using var clamp = _channel.Register<JsonElement, float>("actors.check_damage_modifier",
            args => args.GetProperty("delta").GetSingle());
        using var temporary = _channel.Register<JsonElement, bool>("actors.check_temporary_modifiers", _ => true);
        using var special = _channel.Register<JsonElement, float>("actors.modify_special", args =>
        {
            Assert.Equal(value.FormId, args.GetProperty("actorValueFormId").GetUInt32());
            Assert.Equal(value.Session, args.GetProperty("actorValueSession").GetUInt64());
            return 5 + args.GetProperty("delta").GetSingle();
        });
        using var reward = _channel.Register<JsonElement, bool>("actors.reward_experience", args =>
        {
            Assert.Equal(2.5f, args.GetProperty("amount").GetSingle());
            Assert.True(args.GetProperty("direct").GetBoolean());
            Assert.Equal(target.FormId, args.GetProperty("actionTargetFormId").GetUInt32());
            Assert.Equal(target.Session, args.GetProperty("actionTargetSession").GetUInt64());
            Assert.Equal(JsonValueKind.Null, args.GetProperty("killWeaponFormId").ValueKind);
            Assert.Equal(JsonValueKind.Null, args.GetProperty("killWeaponSession").ValueKind);
            return true;
        });
        using var skill = _channel.Register<JsonElement, bool>("actors.use_skill",
            args => args.GetProperty("sourceFormId").GetUInt32() == target.FormId);

        Assert.Equal(-1.5f, _channel.Query(new CheckActorDamageModifier(actor, value, -1.5f)));
        Assert.True(_channel.Execute(new CheckActorTemporaryModifiers(actor)));
        Assert.Equal(4.5f, _channel.Execute(new ModifyActorSpecial(actor, value, -0.5f)));
        Assert.True(_channel.Execute(new RewardActorExperience(actor, 2.5f, true, target)));
        Assert.True(_channel.Execute(new UseActorSkill(actor, value, 1, target)));
    }

    [Fact]
    public void InvalidProgressionArgumentsFailBeforeDispatch()
    {
        var actor = CreateActor(_channel);
        var other = CreateActor(new NativeChannel(_channelBinding));
        var value = Definition(_channel, "AVIF").As<ActorValue>();
        var perk = Definition(_channel, "PERK", 8).As<Perk>();
        var spell = Definition(other.Messages, "SPEL").As<MagicItem>();
        var point = (PerkEntryPoint)158;

        Assert.Throws<ArgumentException>(() => _channel.Execute(new AddActorPerk(actor, perk, 0)));
        Assert.Throws<ArgumentException>(() => _channel.Query(new CheckActorCast(actor, spell)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new RewardActorExperience(actor, 1, true, null, other)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new UseActorSkill(actor, value, 1, other)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new HasActorPerkEntries(actor, point)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetActorPerkEntries(actor, point)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new RewardActorExperience(actor, -1, false)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new ModifyActorSpecial(actor, value, float.NaN)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Query(new CheckActorDamageModifier(actor, value, float.PositiveInfinity)));
    }
}
