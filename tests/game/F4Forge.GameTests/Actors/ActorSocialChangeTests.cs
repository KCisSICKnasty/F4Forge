using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorSocialChanges")]
public sealed class ActorSocialChangeTests
{
    [GameTest]
    [Covers(typeof(SetActorCrimeGold)), CoversNative("RE::Actor::SetCrimeGoldValue")]
    [Covers(typeof(ModifyActorCrimeGold)), CoversNative("RE::Actor::ModCrimeGoldValue")]
    [Covers(typeof(RemoveActorCrimeGold)), CoversNative("RE::Actor::RemoveCrimeGoldValue")]
    public void NonviolentGoldRoundTripsFromZero(GameTestContext test)
    {
        SocialFixture.RequireScenario(test, "gold");
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var faction = SocialFixture.Resolve<Faction>(test, "F4FORGE_TEST_CRIME_FACTION");
        var balance = new GetActorCrimeGold(player, faction);
        test.Assert.Equal(0u, test.Messages.Query(balance));
        test.OnCleanup(() => test.Messages.Execute(new SetActorCrimeGold(player, faction, false, 0)));
        test.Messages.Execute(new SetActorCrimeGold(player, faction, false, 5));
        test.Assert.Equal(5u, test.Messages.Query(balance));
        test.Messages.Execute(new ModifyActorCrimeGold(player, faction, false, -2));
        test.Assert.Equal(3u, test.Messages.Query(balance));
        // The player implementation adds the signed argument to its crime counters.
        test.Messages.Execute(new RemoveActorCrimeGold(player, faction, false, -1));
        test.Assert.Equal(2u, test.Messages.Query(balance));
    }

    [GameTest]
    [Covers(typeof(RaiseActorTrespassAlarm)), CoversNative("RE::Actor::TrespassAlarm")]
    public void TrespassUsesThePreparedPropertyAndOwner(GameTestContext test)
    {
        SocialFixture.RequireScenario(test, "trespass");
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var property = SocialFixture.Resolve<Reference>(test, "F4FORGE_TEST_PROPERTY");
        var faction = SocialFixture.Resolve<Faction>(test, "F4FORGE_TEST_CRIME_FACTION");
        test.Assert.True(test.Messages.Execute(new RaiseActorTrespassAlarm(player, property, faction, -1)));
    }

    [GameTest]
    [Covers(typeof(PayActorFine)), CoversNative("RE::Actor::PayFine")]
    public void FineClearsThePreparedDebt(GameTestContext test)
    {
        SocialFixture.RequireScenario(test, "fine");
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var faction = SocialFixture.Resolve<Faction>(test, "F4FORGE_TEST_CRIME_FACTION");
        var balance = new GetActorCrimeGold(player, faction);
        test.Assert.True(test.Messages.Query(balance) > 0);
        test.Messages.Execute(new PayActorFine(player, faction, MoveToMarker: false, RemoveStolenItems: false));
        test.Assert.Equal(0u, test.Messages.Query(balance));
    }

    [GameTest]
    [Covers(typeof(SendActorToPrison)), CoversNative("RE::Actor::GoToPrison")]
    public void PlayerCanRequestJail(GameTestContext test)
    {
        SocialFixture.RequireScenario(test, "jail");
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var faction = SocialFixture.Resolve<Faction>(test, "F4FORGE_TEST_CRIME_FACTION");
        test.Assert.True(test.Messages.Execute(new SendActorToPrison(player, faction, RemoveItems: false, RealJail: true)));
    }

    [GameTest]
    [Covers(typeof(ServeActorPrisonTime)), CoversNative("RE::Actor::ServePrisonTime")]
    public void PlayerCanServeAnExistingSentence(GameTestContext test)
    {
        SocialFixture.RequireScenario(test, "sentence");
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        test.Assert.True(test.Messages.Execute(new ServeActorPrisonTime(player)));
    }

    [GameTest]
    [Covers(typeof(CalculateActorDetection)), CoversNative("RE::Actor::CalculateDetectionFormula")]
    [Covers(typeof(ForceActorDetection)), CoversNative("RE::Actor::ForceDetect")]
    public void ActiveNpcCalculatesDetectionAroundAForcedRequest(GameTestContext test)
    {
        SocialFixture.RequireScenario(test, "detection");
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var npc = SocialFixture.Npc(test);
        var calculate = new CalculateActorDetection(npc, player);
        var before = test.Messages.Execute(calculate);
        test.Assert.True(float.IsFinite(before.DetectedLocation.X));
        test.Assert.True(test.Messages.Execute(new ForceActorDetection(npc, player, true, 1)));
        var after = test.Messages.Execute(calculate);
        test.Assert.True(float.IsFinite(after.DetectedLocation.X));
    }
}
