using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorSpatial")]
public sealed class ActorSpatialTests
{
    [GameTest]
    [Covers(typeof(GetActorHeading)), CoversNative("RE::Actor::GetHeading")]
    [Covers(typeof(GetActorEyeHeading)), CoversNative("RE::Actor::GetEyeHeading")]
    [Covers(typeof(GetActorEyeAngles)), CoversNative("RE::Actor::GetEyeAngles")]
    [Covers(typeof(GetActorCurrentEyeLevel)), CoversNative("RE::Actor::GetCurrentEyeLevel")]
    public void PlayerHeadingsAndEyeLevelAreFinite(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var angles = test.Messages.Query(new GetActorEyeAngles(player));
        test.Assert.True(float.IsFinite(angles.Heading));
        test.Assert.True(float.IsFinite(angles.Looking));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetActorHeading(player))));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetActorEyeHeading(player))));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetActorCurrentEyeLevel(player))));
    }

    [GameTest]
    [Covers(typeof(GetActorEyeVector)), CoversNative("RE::Actor::GetEyeVector")]
    [Covers(typeof(GetActorAimVector)), CoversNative("RE::Actor::GetAimVector")]
    [Covers(typeof(GetActorLineOfSightPosition)), CoversNative("RE::Actor::CalculateLOSLocation")]
    [Covers(typeof(IsActorAtPoint)), CoversNative("RE::Actor::IsAtPoint")]
    public void PlayerSightAndPositionAreReadable(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var position = test.Messages.Query(new GetReferenceSnapshot(player)).Position;
        test.Assert.True(test.Messages.Query(new IsActorAtPoint(player, position, 1, AlwaysTestHeight: true)));
        foreach (var offset in new[] { false, true })
        {
            var eyes = test.Messages.Query(new GetActorEyeVector(player, offset));
            CheckPosition(test, eyes.Origin);
            CheckDirection(test, eyes.Direction);
        }
        CheckDirection(test, test.Messages.Query(new GetActorAimVector(player)));
        var head = test.Messages.Query(new GetActorLineOfSightPosition(player, ActorLineOfSightLocation.Head));
        CheckPosition(test, head);
    }

    [GameTest]
    [Covers(typeof(GetActorAlpha)), CoversNative("RE::Actor::GetAlpha")]
    [Covers(typeof(GetActor3DUpdateFlag)), CoversNative("RE::Actor::Get3DUpdateFlag")]
    [Covers(typeof(GetActorBodyPartData)), CoversNative("RE::Actor::GetBodyPartData")]
    public void PlayerAppearanceUsesCurrentSession(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var alpha = test.Messages.Query(new GetActorAlpha(player));
        test.Assert.True(alpha is >= 0 and <= 1);
        var flag = new GetActor3DUpdateFlag(player, Actor3DUpdateFlag.Model);
        test.Assert.Equal(test.Messages.Query(flag), test.Messages.Query(flag));
        var body = test.Assert.NotNull(test.Objects.Query(new GetActorBodyPartData(player)));
        test.Assert.Equal(player.Session, body.Session);
        test.Assert.Equal("BPTD", body.Snapshot.Type);
    }

    [GameTest]
    [Covers(typeof(GetActorMount)), CoversNative("RE::Actor::GetMountHandle")]
    [Covers(typeof(GetActorLastRiddenMount)), CoversNative("RE::Actor::QLastRiddenMount")]
    public void PlayerMountsAreOptionalActorReferences(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var current = test.Objects.Query(new GetActorMount(player));
        var previous = test.Objects.Query(new GetActorLastRiddenMount(player));
        foreach (var mount in new[] { current, previous })
        {
            if (mount is not null)
            {
                test.Assert.Equal(player.Session, mount.Session);
                test.Assert.True(mount.FormId != player.FormId);
            }
        }
    }

    private static void CheckPosition(GameTestContext test, Position position)
    {
        test.Assert.True(float.IsFinite(position.X) && float.IsFinite(position.Y) && float.IsFinite(position.Z));
    }

    private static void CheckDirection(GameTestContext test, Direction direction)
    {
        test.Assert.True(float.IsFinite(direction.X) && float.IsFinite(direction.Y) && float.IsFinite(direction.Z));
    }
}
