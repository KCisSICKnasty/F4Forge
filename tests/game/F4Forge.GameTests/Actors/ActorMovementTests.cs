using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorMovement")]
public sealed class ActorMovementTests
{
    [GameTest]
    [Covers(typeof(GetActorCollisionFilter)), CoversNative("RE::Actor::GetCollisionFilter")]
    [Covers(typeof(GetActorCurrentCollisionGroup)), CoversNative("RE::Actor::GetCurrentCollisionGroup")]
    [Covers(typeof(GetActorControllerFlags))]
    public void PlayerFilterMatchesTheCurrentGroupWhenUnmounted(GameTestContext test)
    {
        var actor = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var flags = test.Messages.Query(new GetActorControllerFlags(actor));
        var filter = test.Messages.Query(new GetActorCollisionFilter(actor));
        test.Assert.Equal(flags.HasValue, filter is not null);
        var group = test.Messages.Query(new GetActorCurrentCollisionGroup(actor));
        if (test.Objects.Query(new GetActorMount(actor)) is null)
        {
            test.Assert.Equal((uint)(filter?.SystemGroup ?? 0), group);
        }
    }

    [GameTest]
    [Covers(typeof(GetActorClosestBone)), CoversNative("RE::Actor::GetClosestBone")]
    public void LoadedNpcHasABoneNearTheHead(GameTestContext test)
    {
        var actor = SocialFixture.Npc(test);
        var head = test.Messages.Query(new GetActorLineOfSightPosition(actor, ActorLineOfSightLocation.Head));
        var lookup = new GetActorClosestBone(actor, head, new Direction(0, 0, -1));
        var bone = test.Assert.NotNull(test.Messages.Query(lookup));
        test.Assert.True(float.IsFinite(bone.WorldPosition.X));
        test.Assert.True(float.IsFinite(bone.WorldPosition.Y));
        test.Assert.True(float.IsFinite(bone.WorldPosition.Z));
        test.Assert.Equal(bone, test.Messages.Query(lookup));
    }

    [GameTest]
    [Covers(typeof(GetActorMotionState))]
    public void PlayerMotionStateIsStableWithinAFrame(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var motion = new GetActorMotionState(player);
        test.Assert.Equal(test.Messages.Query(motion), test.Messages.Query(motion));
    }
}
