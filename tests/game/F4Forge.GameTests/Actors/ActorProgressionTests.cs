using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorProgression")]
public sealed class ActorProgressionTests
{
    [GameTest]
    [Covers(typeof(GetActorPerkRank)), CoversNative("RE::Actor::GetPerkRank")]
    public void PerkRankIsStableWithinAFrame(GameTestContext test)
    {
        var actor = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var perk = FirstDefinition<Perk>(test, "PERK");
        var query = new GetActorPerkRank(actor, perk);
        var rank = test.Messages.Query(query);
        test.Assert.Equal(rank, test.Messages.Query(query));
    }

    [GameTest]
    [Covers(typeof(HasActorPerkEntries)), CoversNative("RE::Actor::HasPerkEntries")]
    [Covers(typeof(GetActorPerkEntries)), CoversNative("RE::Actor::ForEachPerkEntry")]
    public void ActiveEntriesResolveToLoadedPerks(GameTestContext test)
    {
        var actor = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        foreach (var point in Enum.GetValues<PerkEntryPoint>())
        {
            if (!test.Messages.Query(new HasActorPerkEntries(actor, point)))
            {
                continue;
            }

            var entries = test.Messages.Query(new GetActorPerkEntries(actor, point));
            test.Assert.True(entries.Length > 0);
            foreach (var entry in entries)
            {
                test.Assert.Equal(actor.Session, entry.Session);
                test.Assert.True(entry.Index >= 0);
                test.Assert.NotNull(test.Objects.Query(new FormById<Perk>(entry.PerkFormId)));
            }
            return;
        }
        test.Skip("The player has no active entry point to visit.");
    }

    [GameTest]
    [Covers(typeof(CanActorUseIdle)), CoversNative("RE::Actor::CanUseIdle")]
    public void IdleEligibilityIsStableWithinAFrame(GameTestContext test)
    {
        var actor = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var idle = FirstDefinition<Idle>(test, "IDLE");
        var query = new CanActorUseIdle(actor, idle);
        var eligible = test.Messages.Query(query);
        test.Assert.Equal(eligible, test.Messages.Query(query));
    }

    [GameTest]
    [Covers(typeof(CheckActorCast)), CoversNative("RE::Actor::CheckCast")]
    public void SuccessfulCastChecksHaveNoFailureCode(GameTestContext test)
    {
        var actor = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var spell = FirstDefinition<MagicItem>(test, "SPEL");
        foreach (var dual in new[] { false, true })
        {
            var result = test.Messages.Query(new CheckActorCast(actor, spell, dual));
            test.Assert.True(!result.CanCast || result.ReasonCode is null);
        }
    }

    [GameTest]
    [Covers(typeof(CheckActorDamageModifier)), CoversNative("RE::Actor::CheckClampDamageModifier")]
    public void DamageCheckLeavesHealthUnchanged(GameTestContext test)
    {
        var actor = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var health = test.Assert.NotNull(test.Objects.Query(new FormById<ActorValue>(VanillaForms.HealthActorValue)));
        var before = test.Messages.Query(new GetActorValue(actor, health));
        var delta = test.Messages.Query(new CheckActorDamageModifier(actor, health, -1));
        test.Assert.True(float.IsFinite(delta));
        test.Assert.Near(before, test.Messages.Query(new GetActorValue(actor, health)));
    }

    private static T FirstDefinition<T>(GameTestContext test, string type) where T : Form, IFormType<T>
    {
        var page = test.Messages.QueryPage(new FormsByType<T>(type, Limit: 1));
        if (page.Items.Count == 0)
        {
            test.Skip($"No {type} definition is loaded.");
        }
        return page.Items[0];
    }
}
