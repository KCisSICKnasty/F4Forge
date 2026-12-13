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
    public void CollisionFilterPreservesUnknownBitsAndDistinguishesAMissingController()
    {
        var actor = CreateActor(_channel);
        uint? raw = null;
        using var filter = _channel.Register<JsonElement, object?>("actors.get_collision_filter",
            _ => raw.HasValue ? new { Raw = raw.Value } : null);
        using var group = _channel.Register<JsonElement, uint>("actors.get_current_collision_group", _ => uint.MaxValue);
        using var flags = _channel.Register<JsonElement, uint?>("actors.get_controller_flags", _ => raw);

        Assert.Null(_channel.Query(new GetActorCollisionFilter(actor)));
        Assert.Null(_channel.Query(new GetActorControllerFlags(actor)));
        raw = 0;
        Assert.Equal(new ActorCollisionFilter(0), _channel.Query(new GetActorCollisionFilter(actor)));
        Assert.Equal(0u, _channel.Query(new GetActorControllerFlags(actor)));

        raw = 0xABCD_E591;
        var value = Assert.IsType<ActorCollisionFilter>(_channel.Query(new GetActorCollisionFilter(actor)));
        Assert.Equal(raw.Value, value.Raw);
        Assert.Equal(0x11, value.Layer);
        Assert.Equal(5, value.BipedPart);
        Assert.True(value.NoCollision);
        Assert.True(value.LinkedGroup);
        Assert.Equal(0xABCD, value.SystemGroup);
        Assert.Equal(uint.MaxValue, _channel.Query(new GetActorCurrentCollisionGroup(actor)));
    }

    [Fact]
    public void BoneLookupPreservesDirectionNameAndMissingResults()
    {
        var actor = CreateActor(_channel, 21);
        var point = new Position(1, 2, 3);
        var query = new GetActorClosestBone(actor, point, new Direction(-2, 0, 1));
        ActorBone? result = new ActorBone("Bone \u03A9", new Position(5, 6, -1));
        using var lookup = _channel.Register<JsonElement, ActorBone?>("actors.get_closest_bone", args =>
        {
            Assert.Equal(actor.FormId, args.GetProperty("formId").GetUInt32());
            Assert.Equal(actor.Session, args.GetProperty("session").GetUInt64());
            Assert.Equal(3f, args.GetProperty("impactLocation").GetProperty("z").GetSingle());
            Assert.Equal(-2f, args.GetProperty("movementDirection").GetProperty("x").GetSingle());
            return result;
        });
        Assert.Equal(result, _channel.Query(query));
        result = null;
        Assert.Null(_channel.Query(query));
    }

    [Fact]
    public void MovementCommandsReturnEngineValuesAndPreserveBothDeltas()
    {
        var actor = CreateActor(_channel, 21);
        var point = new Position(-2, 1, 8);
        var angle = new Position(0, 0.25f, 0);
        var motion = new ActorMotionState(true, false);
        using var read = _channel.Register<JsonElement, ActorMotionState>("actors.get_motion_state", _ => motion);
        Assert.Equal(motion, _channel.Query(new GetActorMotionState(actor)));

        void Check<T>(ICommand<T> command, string route, T expected, Action<JsonElement>? inspect = null)
        {
            using var registration = _channel.Register<JsonElement, T>(route, args =>
            {
                Assert.Equal(actor.FormId, args.GetProperty("formId").GetUInt32());
                Assert.Equal(actor.Session, args.GetProperty("session").GetUInt64());
                inspect?.Invoke(args);
                return expected;
            });
            Assert.Equal(expected, _channel.Execute(command));
        }

        Check(new SetActorAvoidanceDisabled(actor, true), "actors.set_avoidance_disabled",
            ActorAvoidanceResult.NoEffect, args => Assert.True(args.GetProperty("disabled").GetBoolean()));
        Check(new ModifyActorMovementData(actor, 0.125f, point, angle), "actors.modify_movement_data",
            new ActorMovementDelta(angle, point), args =>
            {
                Assert.Equal(0.125f, args.GetProperty("deltaSeconds").GetSingle());
                Assert.Equal(-2f, args.GetProperty("moveDelta").GetProperty("x").GetSingle());
                Assert.Equal(0.25f, args.GetProperty("angleDelta").GetProperty("y").GetSingle());
            });
        Check(new UpdateActorControllerSimulationSettings(actor), "actors.update_controller_simulation_settings", 0u);
        Check(new UpdateActorFadeSettings(actor), "actors.update_fade_settings", uint.MaxValue);
        Check(new UpdateActorCombatControllerSettings(actor), "actors.update_combat_controller_settings", 7u);
        Check(new UpdateActorMotionDrivenState(actor), "actors.update_motion_driven_state", motion);
        Check(new UpdateActor3DPosition(actor), "actors.update_3d_position", point);
        Check(new UpdateActorAlpha(actor), "actors.update_alpha", 0.5f);
    }

    [Fact]
    public void MovementRejectsInvalidVectorsTimeStepsAndForeignActorsBeforeDispatch()
    {
        var actor = CreateActor(_channel);
        var foreign = CreateActor(new NativeChannel(_channelBinding));
        var invalid = new Position(0, float.NaN, 0);
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetActorCollisionFilter(foreign)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new UpdateActorFadeSettings(foreign)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Query(new GetActorClosestBone(actor, invalid, new Direction(0, 0, 1))));
        foreach (var value in new[] { 0, float.Epsilon, float.MaxValue, float.PositiveInfinity, float.NaN })
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _channel.Query(new GetActorClosestBone(actor, default, new Direction(value, 0, 0))));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new ModifyActorMovementData(actor, 0, default, default)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new ModifyActorMovementData(actor, float.NaN, default, default)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new ModifyActorMovementData(actor, 1, invalid, default)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new ModifyActorMovementData(actor, 1, default, invalid)));
    }
}
