using System.Text.Json;
using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Interop;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    private static Actor CreateActor(NativeChannel channel, uint id = 20)
    {
        var snapshot = new FormSnapshot(id, 7, "ACHR", "Actor", "", true, true, false);
        return new Form(channel, snapshot).As<Actor>();
    }

    [Fact]
    public void ActorStateQueriesSendOnlyTheScopedIdentity()
    {
        var actor = CreateActor(_channel);

        void Check<T>(IQuery<T> query, string route, T value)
        {
            using var registration = _channel.Register<JsonElement, T>(route, arguments =>
            {
                Assert.Equal(2, arguments.EnumerateObject().Count());
                Assert.Equal(actor.FormId, arguments.GetProperty("formId").GetUInt32());
                Assert.Equal(actor.Session, arguments.GetProperty("session").GetUInt64());
                return value;
            });
            Assert.Equal(value, _channel.Query(query));
        }

        Check(new GetActorLevel(actor), "actors.get_level", short.MinValue);
        Check(new GetActorMobilityCrippled(actor), "actors.get_mobility_crippled", byte.MaxValue);
        Check(new GetActorAcrobatics(actor), "actors.get_acrobatics", 1.25f);
        Check(new GetActorDesiredSpeed(actor), "actors.get_desired_speed", 12.5f);
        Check(new IsActorGhost(actor), "actors.is_ghost", false);
        Check(new IsActorVisible(actor), "actors.is_visible", false);
        Check(new IsActorSneaking(actor), "actors.is_sneaking", false);
        Check(new IsActorJumping(actor), "actors.is_jumping", false);
        Check(new IsActorInCombat(actor), "actors.is_in_combat", false);
        Check(new HasActorBeenAttacked(actor), "actors.has_been_attacked", false);
        Check(new IsActorFollowing(actor), "actors.is_following", false);
        Check(new IsActorCrippled(actor), "actors.is_crippled", false);
        Check(new IsActorQuadruped(actor), "actors.is_quadruped", false);
        Check(new GetActorCannibal(actor), "actors.get_cannibal", false);
        Check(new GetActorVampireFeed(actor), "actors.get_vampire_feed", false);
        Check(new IsActorCachedOwnerNpc(actor), "actors.cached_owner_is_npc", false);
        Check(new IsActorCachedOwnerUndead(actor), "actors.cached_owner_is_undead", false);
        Check(new IsActorCachedOwnerInCombatantFaction(actor), "actors.cached_owner_is_in_combatant_faction", false);
        Check(new CanInterpolateActorAnimation(actor), "actors.can_interpolate_animation", false);
        Check(new ShouldUpdateActorCharacter(actor), "actors.should_do_character_update", false);
        Check(new ShouldActorPivotToFaceCamera(actor), "actors.should_pivot_to_face_camera", false);
        Check(new ShouldActorHandleEquipNow(actor), "actors.should_handle_equip_now", false);
        Check(new IsActorPowerAttackCoolingDown(actor), "actors.is_power_attack_cooling_down", false);
        Check(new IsActorPathValid(actor), "actors.is_path_valid", false);
        Check(new IsActorPathing(actor), "actors.is_pathing", false);
        Check(new IsActorPathingComplete(actor), "actors.is_pathing_complete", false);
    }

    [Theory]
    [InlineData(0U, ActorSex.Male)]
    [InlineData(1U, ActorSex.Female)]
    [InlineData(uint.MaxValue, ActorSex.None)]
    public void ActorSexUsesUnsignedEngineValues(uint value, ActorSex expected)
    {
        var actor = CreateActor(_channel);
        using var registration = _channel.Register<JsonElement, uint>("actors.get_sex", _ => value);

        Assert.Equal(expected, _channel.Query(new GetActorSex(actor)));
    }

    [Fact]
    public void BaseNpcIsAScopedDefinitionAndRejectsReferences()
    {
        var actor = CreateActor(_channel);
        var objects = new GameObjects(_channel);
        var definition = new FormSnapshot(7, actor.Session, "NPC_", "Игрок", "Player", false, false, false);
        FormSnapshot? result = definition;
        using var registration = _channel.Register<JsonElement, FormSnapshot?>("actors.get_npc", arguments =>
        {
            Assert.Equal(actor.FormId, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(actor.Session, arguments.GetProperty("session").GetUInt64());
            return result;
        });

        var query = new GetActorBaseNpc(actor);
        var npc = Assert.IsType<Npc>(objects.Query(query));
        Assert.Same(_channel, npc.Messages);
        Assert.Equal(definition, npc.Snapshot);

        result = actor.Snapshot;
        Assert.Throws<InvalidCastException>(() => objects.Query(query));
        result = definition with { IsReference = true };
        Assert.Throws<InvalidCastException>(() => objects.Query(query));
        result = null;
        Assert.Null(objects.Query(query));
    }

    [Fact]
    public void ActorQueriesRejectForeignChannelsAndRetargetedCopiesBeforeTransport()
    {
        var actor = CreateActor(_channel);
        var other = CreateActor(_channel, 21);
        var foreign = new NativeChannel(_channelBinding);
        var query = new GetActorLevel(actor);

        Assert.Throws<ArgumentException>(() => foreign.Query(query));
        Assert.Throws<ArgumentException>(() => _channel.Query(query with { Actor = other }));
        Assert.Throws<ArgumentException>(() => _channel.Query(query with { Form = other }));
        Assert.Throws<ArgumentNullException>(() => _channel.Query(new IsActorSneaking(null!)));
        Assert.Throws<ArgumentException>(() => new GameObjects(foreign).Query(new GetActorBaseNpc(actor)));
    }
}
