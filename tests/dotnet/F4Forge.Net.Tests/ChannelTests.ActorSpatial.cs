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
    public void SightQueriesPreserveBothOutputsAndSampleOptions()
    {
        var actor = CreateActor(_channel);
        var position = new Position(10, 20, -5);
        var direction = new Direction(0, -1, 0);
        var eyes = new ActorEyeVector(position, direction);
        var angles = new ActorEyeAngles(1.5f, -0.25f);

        void Check<T>(IQuery<T> query, string route, T expected, Action<JsonElement>? inspect = null)
        {
            using var registration = _channel.Register<JsonElement, T>(route, arguments =>
            {
                Assert.Equal(actor.FormId, arguments.GetProperty("formId").GetUInt32());
                Assert.Equal(actor.Session, arguments.GetProperty("session").GetUInt64());
                inspect?.Invoke(arguments);
                return expected;
            });
            Assert.Equal(expected, _channel.Query(query));
        }

        Check(new GetActorHeading(actor), "actors.get_heading", 1.25f);
        Check(new GetActorEyeHeading(actor), "actors.get_eye_heading", -0.5f);
        Check(new GetActorEyeAngles(actor), "actors.get_eye_angles", angles);
        Check(new GetActorCurrentEyeLevel(actor), "actors.get_current_eye_level", 75f);
        Check(new GetActorAimVector(actor), "actors.get_aim_vector", direction);
        Check(new GetActorAlpha(actor), "actors.get_alpha", 0.5f);
        Check(new GetActorEyeVector(actor, IncludeCameraOffset: true), "actors.get_eye_vector", eyes,
            args => Assert.True(args.GetProperty("includeCameraOffset").GetBoolean()));
        Check(new GetActorLineOfSightPosition(actor, ActorLineOfSightLocation.Torso),
            "actors.get_line_of_sight_position", position, args => Assert.Equal(3, args.GetProperty("location").GetInt32()));
        Check(new GetActor3DUpdateFlag(actor, Actor3DUpdateFlag.Dismemberment), "actors.get_3d_update_flag", false,
            args => Assert.Equal(2048, args.GetProperty("flag").GetInt32()));
        Check(new IsActorAtPoint(actor, position, 4, ExpandRadius: true), "actors.is_at_point", true, args =>
        {
            Assert.Equal(-5, args.GetProperty("point").GetProperty("z").GetSingle());
            Assert.Equal(4, args.GetProperty("radius").GetSingle());
            Assert.True(args.GetProperty("expandRadius").GetBoolean());
            Assert.False(args.GetProperty("alwaysTestHeight").GetBoolean());
        });
    }

    [Fact]
    public void BodyPartsAndMountsUseTypedScopedLookups()
    {
        var actor = CreateActor(_channel);
        var mount = CreateActor(_channel, 21);
        var objects = new GameObjects(_channel);
        var body = new FormSnapshot(50, actor.Session, "BPTD", "Body", "", false, false, false);
        using var bodyRoute = _channel.Register<JsonElement, FormSnapshot>("actors.get_body_part_data", _ => body);
        using var current = _channel.Register<JsonElement, FormSnapshot?>("actors.get_mount", _ => null);
        using var last = _channel.Register<JsonElement, FormSnapshot>("actors.get_last_ridden_mount", _ => mount.Snapshot);

        var definition = Assert.IsType<BodyPartData>(objects.Query(new GetActorBodyPartData(actor)));
        Assert.Same(_channel, definition.Messages);
        Assert.Equal(body, definition.Snapshot);
        Assert.Throws<InvalidCastException>(() => actor.As<BodyPartData>());
        Assert.Null(objects.Query(new GetActorMount(actor)));
        var previous = Assert.IsType<Actor>(objects.Query(new GetActorLastRiddenMount(actor)));
        Assert.Equal(mount.FormId, previous.FormId);
        Assert.Same(_channel, previous.Messages);
    }

    [Fact]
    public void SpatialCommandsSendExactOptionsAndPreserveFalse()
    {
        var actor = CreateActor(_channel);
        var mount = CreateActor(_channel, 21);

        JsonElement Execute(ICommand<bool> command, string route, bool result = true)
        {
            JsonElement input = default;
            using var registration = _channel.Register<JsonElement, bool>(route, args =>
            {
                input = args.Clone();
                return result;
            });
            Assert.Equal(result, _channel.Execute(command));
            Assert.Equal(actor.FormId, input.GetProperty("formId").GetUInt32());
            Assert.Equal(actor.Session, input.GetProperty("session").GetUInt64());
            return input;
        }

        var position = Execute(new SetActorPosition(actor, new Position(-1, 2, 3)), "actors.set_position");
        Assert.True(position.GetProperty("updateCharacterController").GetBoolean());
        Assert.Equal(-1, position.GetProperty("position").GetProperty("x").GetSingle());
        var heading = Execute(new SetActorHeading(actor, 0.75f), "actors.set_heading");
        Assert.Equal(0.75f, heading.GetProperty("heading").GetSingle());
        var sneaking = Execute(new SetActorSneaking(actor, true), "actors.set_sneaking", result: false);
        Assert.True(sneaking.GetProperty("sneaking").GetBoolean());
        var alpha = Execute(new SetActorAlpha(actor, 0.5f), "actors.set_alpha");
        Assert.Equal(0.5f, alpha.GetProperty("alpha").GetSingle());
        var refraction = Execute(new SetActorRefraction(actor, false, 0.25f), "actors.set_refraction");
        Assert.False(refraction.GetProperty("enabled").GetBoolean());
        Assert.Equal(0.25f, refraction.GetProperty("power").GetSingle());
        Execute(new SetActorStartingPosition(actor), "actors.set_starting_position");

        const string route = "actors.set_last_ridden_mount";
        var assigned = Execute(new SetActorLastRiddenMount(actor, mount), route);
        Assert.Equal(mount.FormId, assigned.GetProperty("mountFormId").GetUInt32());
        Assert.Equal(mount.Session, assigned.GetProperty("mountSession").GetUInt64());
        var cleared = Execute(new SetActorLastRiddenMount(actor, null), route);
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("mountFormId").ValueKind);
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("mountSession").ValueKind);
    }

    [Fact]
    public void SpatialOperationsRejectInvalidInputsBeforeCallingNativeCode()
    {
        var actor = CreateActor(_channel);
        var other = CreateActor(_channel, 21);
        var stale = new Form(_channel, other.Snapshot with { Session = 6 }).As<Actor>();
        var foreign = CreateActor(new NativeChannel(_channelBinding), 21);
        var invalid = new Position(1, float.PositiveInfinity, 3);

        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetActorLastRiddenMount(actor, stale)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetActorLastRiddenMount(actor, foreign)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetActorLastRiddenMount(actor, actor)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetActorHeading(actor, 0) with { Actor = other }));
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetActorEyeVector(foreign)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new SetActorPosition(actor, invalid)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new SetActorHeading(actor, float.NaN)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new SetActorAlpha(actor, 1.5f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new SetActorRefraction(actor, true, float.NaN)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new IsActorAtPoint(actor, default, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new IsActorAtPoint(actor, invalid, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetActor3DUpdateFlag(actor, (Actor3DUpdateFlag)3)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Query(new GetActorLineOfSightPosition(actor, (ActorLineOfSightLocation)5)));
    }
}
