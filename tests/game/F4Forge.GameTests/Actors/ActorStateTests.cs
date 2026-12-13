using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorState")]
public sealed class ActorStateTests
{
    [GameTest]
    [Covers(typeof(GetActorLevel)), CoversNative("RE::Actor::GetLevel")]
    [Covers(typeof(GetActorSex)), CoversNative("RE::Actor::GetSex")]
    [Covers(typeof(GetActorBaseNpc)), CoversNative("RE::Actor::GetNPC")]
    public void PlayerIdentityMatchesItsReference(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        CheckIdentity(test, player);
    }

    [GameTest]
    public void NonPlayerIdentityMatchesItsReference(GameTestContext test)
    {
        var page = test.Messages.QueryPage(new FormsByType<Actor>("ACHR"));
        var actor = page.Items.FirstOrDefault(item => item.FormId != VanillaForms.Player);
        if (actor is null)
        {
            test.Skip("No non-player actor reference was available in the first ACHR page.");
        }
        CheckIdentity(test, actor);
    }

    [GameTest]
    public void NonActorAndStaleSessionAreRejected(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var wrongType = new { FormId = VanillaForms.Stimpak, player.Session };
        var stale = new { player.FormId, Session = player.Session + 1 };
        test.Assert.Throws<MessageException>(() => test.Messages.Call<short>("actors.get_level", wrongType));
        test.Assert.Throws<MessageException>(() => test.Messages.Call<short>("actors.get_level", stale));
    }

    [GameTest]
    [Covers(typeof(IsActorGhost)), CoversNative("RE::Actor::GetGhost")]
    [Covers(typeof(IsActorVisible)), CoversNative("RE::Actor::IsVisible")]
    [Covers(typeof(IsActorSneaking)), CoversNative("RE::Actor::IsSneaking")]
    [Covers(typeof(IsActorJumping)), CoversNative("RE::Actor::IsJumping")]
    [Covers(typeof(IsActorInCombat)), CoversNative("RE::Actor::IsInCombat")]
    [Covers(typeof(HasActorBeenAttacked)), CoversNative("RE::Actor::HasBeenAttacked")]
    [Covers(typeof(IsActorFollowing)), CoversNative("RE::Actor::IsFollowing")]
    [Covers(typeof(IsActorCrippled)), CoversNative("RE::Actor::IsCrippled")]
    [Covers(typeof(IsActorQuadruped)), CoversNative("RE::Actor::IsQuadruped")]
    [Covers(typeof(GetActorMobilityCrippled)), CoversNative("RE::Actor::GetMobilityCrippled")]
    public void PlayerStateIsStableWithinOneFrame(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        CheckStable(test, new IsActorGhost(player));
        CheckStable(test, new IsActorVisible(player));
        CheckStable(test, new IsActorSneaking(player));
        CheckStable(test, new IsActorJumping(player));
        CheckStable(test, new IsActorInCombat(player));
        CheckStable(test, new HasActorBeenAttacked(player));
        CheckStable(test, new IsActorFollowing(player));
        CheckStable(test, new IsActorCrippled(player));
        CheckStable(test, new IsActorQuadruped(player));
        CheckStable(test, new GetActorMobilityCrippled(player));
    }

    [GameTest]
    [Covers(typeof(GetActorAcrobatics)), CoversNative("RE::Actor::GetAcrobatics")]
    [Covers(typeof(GetActorCannibal)), CoversNative("RE::Actor::GetCannibal")]
    [Covers(typeof(GetActorVampireFeed)), CoversNative("RE::Actor::GetVampireFeed")]
    [Covers(typeof(IsActorCachedOwnerNpc)), CoversNative("RE::Actor::CalculateCachedOwnerIsNPC")]
    [Covers(typeof(IsActorCachedOwnerUndead)), CoversNative("RE::Actor::CalculateCachedOwnerIsUndead")]
    [Covers(typeof(IsActorCachedOwnerInCombatantFaction)), CoversNative("RE::Actor::CalculateCachedOwnerIsInCombatantFaction")]
    public void PlayerTraitsAreReadable(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        CheckStable(test, new GetActorCannibal(player));
        CheckStable(test, new GetActorVampireFeed(player));
        CheckStable(test, new IsActorCachedOwnerNpc(player));
        CheckStable(test, new IsActorCachedOwnerUndead(player));
        CheckStable(test, new IsActorCachedOwnerInCombatantFaction(player));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetActorAcrobatics(player))));
    }

    [GameTest]
    [Covers(typeof(CanInterpolateActorAnimation)), CoversNative("RE::Actor::GetAnimationCanBeInterpolated")]
    [Covers(typeof(ShouldUpdateActorCharacter)), CoversNative("RE::Actor::ShouldDoCharacterUpdate")]
    [Covers(typeof(ShouldActorPivotToFaceCamera)), CoversNative("RE::Actor::ShouldPivotToFaceCamera")]
    [Covers(typeof(ShouldActorHandleEquipNow)), CoversNative("RE::Actor::ShouldHandleEquipNow")]
    [Covers(typeof(IsActorPowerAttackCoolingDown)), CoversNative("RE::Actor::IsPowerAttackCoolingDown")]
    public void PlayerUpdateDecisionsAreStableWithinOneFrame(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        CheckStable(test, new CanInterpolateActorAnimation(player));
        CheckStable(test, new ShouldUpdateActorCharacter(player));
        CheckStable(test, new ShouldActorPivotToFaceCamera(player));
        CheckStable(test, new ShouldActorHandleEquipNow(player));
        CheckStable(test, new IsActorPowerAttackCoolingDown(player));
    }

    [GameTest]
    [Covers(typeof(IsActorPathValid)), CoversNative("RE::Actor::IsPathValid")]
    [Covers(typeof(IsActorPathing)), CoversNative("RE::Actor::IsPathing")]
    [Covers(typeof(IsActorPathingComplete)), CoversNative("RE::Actor::IsPathingComplete")]
    [Covers(typeof(GetActorDesiredSpeed)), CoversNative("RE::Actor::GetDesiredSpeed")]
    public void PlayerMovementQueriesAreReadable(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        CheckStable(test, new IsActorPathValid(player));
        CheckStable(test, new IsActorPathing(player));
        CheckStable(test, new IsActorPathingComplete(player));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetActorDesiredSpeed(player))));
    }

    private static void CheckIdentity(GameTestContext test, Actor actor)
    {
        var reference = test.Messages.Query(new GetReferenceSnapshot(actor));
        var definition = test.Assert.NotNull(test.Objects.Query(new GetActorBaseNpc(actor)));
        test.Assert.Equal(reference.BaseFormId, definition.FormId);
        test.Assert.Equal(actor.Session, definition.Session);
        test.Assert.False(definition.Snapshot.IsReference);
        test.Assert.True(test.Messages.Query(new GetActorLevel(actor)) > 0);
        test.Assert.True(Enum.IsDefined(test.Messages.Query(new GetActorSex(actor))));
    }

    // The synchronous test runs on the game thread without advancing the simulation.
    private static void CheckStable<T>(GameTestContext test, ActorQuery<T> query)
    {
        var first = test.Messages.Query(query);
        test.Assert.Equal(first, test.Messages.Query(query), query.MethodName);
    }
}
