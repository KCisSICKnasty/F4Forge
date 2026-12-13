using System.Globalization;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorSocial")]
public sealed class ActorSocialTests
{
    [GameTest]
    [Covers(typeof(GetActorCrimeTrackingFaction)), CoversNative("RE::Actor::GetCrimeTrackingFaction")]
    [Covers(typeof(GetActorCombatStyle)), CoversNative("RE::Actor::GetCombatStyle")]
    public void OptionalDefinitionsBelongToThePlayerSession(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var faction = test.Objects.Query(new GetActorCrimeTrackingFaction(player));
        if (faction is not null)
        {
            test.Assert.Equal(player.Session, faction.Session);
            test.Assert.NotNull(test.Objects.Query(new FormById<Faction>(faction.FormId)));
        }
        var style = test.Objects.Query(new GetActorCombatStyle(player));
        if (style is not null)
        {
            test.Assert.Equal(player.Session, style.Session);
            test.Assert.NotNull(test.Objects.Query(new FormById<CombatStyle>(style.FormId)));
        }
    }

    [GameTest]
    [Covers(typeof(IsActorInFaction)), CoversNative("RE::Actor::IsInFaction")]
    [Covers(typeof(GetActorCrimeGold)), CoversNative("RE::Actor::GetCrimeGoldValue")]
    public void FactionStateIsStableWithinAFrame(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var page = test.Messages.QueryPage(new FormsByType<Faction>("FACT", Limit: 1));
        if (page.Items.Count == 0)
        {
            test.Skip("No faction is loaded.");
        }
        var membership = new IsActorInFaction(player, page.Items[0]);
        var gold = new GetActorCrimeGold(player, page.Items[0]);
        test.Assert.Equal(test.Messages.Query(membership), test.Messages.Query(membership));
        test.Assert.Equal(test.Messages.Query(gold), test.Messages.Query(gold));
    }

    [GameTest]
    [Covers(typeof(IsActorHostileTo)), CoversNative("RE::Actor::GetHostileToActor")]
    [Covers(typeof(IsValidActorTarget)), CoversNative("RE::Actor::CheckValidTarget")]
    [Covers(typeof(HasActorCombatGroup)), Covers(typeof(DoActorsShareCombatGroup))]
    [CoversNative("RE::Actor::GetCombatGroup")]
    public void SharedGroupsAreSymmetricAndRequireMembership(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var npc = SocialFixture.Npc(test);
        var hostile = new IsActorHostileTo(npc, player);
        var valid = new IsValidActorTarget(npc, player);
        test.Assert.Equal(test.Messages.Query(hostile), test.Messages.Query(hostile));
        test.Assert.Equal(test.Messages.Query(valid), test.Messages.Query(valid));
        var shared = test.Messages.Query(new DoActorsShareCombatGroup(player, npc));
        test.Assert.Equal(shared, test.Messages.Query(new DoActorsShareCombatGroup(npc, player)));
        var playerGroup = test.Messages.Query(new HasActorCombatGroup(player));
        var npcGroup = test.Messages.Query(new HasActorCombatGroup(npc));
        test.Assert.True(!shared || (playerGroup && npcGroup));
    }
}

internal static class SocialFixture
{
    public static Actor Npc(GameTestContext test)
    {
        var actor = Resolve<Actor>(test, "F4FORGE_TEST_DISPOSABLE_ACTOR");
        test.Assert.True(actor.FormId != VanillaForms.Player);
        return actor;
    }

    public static T Resolve<T>(GameTestContext test, string variable) where T : Form, IFormType<T>
    {
        var configuredId = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(configuredId))
        {
            test.Skip($"Set {variable} to the prepared form ID.");
        }
        var id = uint.Parse(configuredId, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return test.Assert.NotNull(test.Objects.Query(new FormById<T>(id)));
    }

    public static void RequireScenario(GameTestContext test, string name)
    {
        if (Environment.GetEnvironmentVariable("F4FORGE_TEST_SOCIAL_SCENARIO") != name)
        {
            test.Skip($"Requires an isolated {name} fixture.");
        }
    }
}
