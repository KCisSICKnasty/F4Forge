using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorCombat")]
public sealed class ActorCombatTests
{
    [GameTest]
    [Covers(typeof(DoesActorUseAttackPercents)), CoversNative("RE::Actor::GetUsesAttackPercents")]
    [Covers(typeof(GetActorPowerAttackPercent)), CoversNative("RE::Actor::GetPowerAttackPercent")]
    [Covers(typeof(GetActorLifeState))]
    public void PlayerReportsAttackDefaultsAndKnownLifeState(GameTestContext test)
    {
        CheckDefaults(test, test.Assert.NotNull(test.Objects.Query(new GetPlayer())));
    }

    [GameTest]
    public void NpcReportsAttackDefaultsAndKnownLifeState(GameTestContext test)
    {
        CheckDefaults(test, SocialFixture.Npc(test));
    }

    private static void CheckDefaults(GameTestContext test, Actor actor)
    {
        test.Assert.True(Enum.IsDefined(test.Messages.Query(new GetActorLifeState(actor))));
        test.Assert.False(test.Messages.Query(new DoesActorUseAttackPercents(actor)));
        test.Assert.Equal((byte)0, test.Messages.Query(new GetActorPowerAttackPercent(actor, 0)));
    }
}
