using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorMovementChanges")]
public sealed class ActorMovementChangeTests
{
    private static Actor Scenario(GameTestContext test, string name)
    {
        if (Environment.GetEnvironmentVariable("F4FORGE_TEST_MOVEMENT_SCENARIO") != name)
        {
            test.Skip($"Select the isolated {name} movement scenario.");
        }
        var actor = SocialFixture.Npc(test);
        test.Assert.True((actor.FormId >> 24) == 0xFF, "Use a runtime-created disposable NPC.");
        return actor;
    }

    [GameTest]
    [Covers(typeof(SetActorAvoidanceDisabled)), CoversNative("RE::Actor::SetAvoidanceDisabled")]
    [Covers(typeof(ModifyActorMovementData)), CoversNative("RE::Actor::ModifyMovementData")]
    public void AdjustingDeltasDoesNotMoveTheNpc(GameTestContext test)
    {
        var actor = Scenario(test, "deltas");
        var snapshot = new GetReferenceSnapshot(actor);
        var before = test.Messages.Query(snapshot).Position;
        var avoidance = test.Messages.Execute(new SetActorAvoidanceDisabled(actor, false));
        test.Assert.Equal(ActorAvoidanceResult.NoEffect, avoidance);
        var move = new Position(1, -2, 0);
        var angle = new Position(0, 0, 0.1f);
        var adjusted = test.Messages.Execute(new ModifyActorMovementData(actor, 1f / 60, move, angle));
        test.Assert.True(float.IsFinite(adjusted.MoveDelta.X));
        test.Assert.True(float.IsFinite(adjusted.MoveDelta.Y));
        test.Assert.True(float.IsFinite(adjusted.MoveDelta.Z));
        test.Assert.Equal(angle, adjusted.AngleDelta);
        test.Assert.Equal(before, test.Messages.Query(snapshot).Position);
    }

    [GameTest]
    [Covers(typeof(UpdateActorControllerSimulationSettings))]
    [CoversNative("RE::Actor::UpdateCharacterControllerSimulationSettings")]
    [Covers(typeof(UpdateActorFadeSettings)), CoversNative("RE::Actor::UpdateFadeSettings")]
    public void ControllerUpdatesPreserveUnrelatedFlags(GameTestContext test)
    {
        var actor = Scenario(test, "controller");
        CheckFlags(test, actor, new UpdateActorControllerSimulationSettings(actor), 1u << 20);
        CheckFlags(test, actor, new UpdateActorFadeSettings(actor), 1u << 18);
    }

    [GameTest]
    [Covers(typeof(UpdateActorCombatControllerSettings)), CoversNative("RE::Actor::UpdateCombatControllerSettings")]
    public void CombatSettingsUseTheActiveController(GameTestContext test)
    {
        var actor = Scenario(test, "combat");
        test.Assert.True(test.Messages.Query(new IsActorInCombat(actor)));
        CheckFlags(test, actor, new UpdateActorCombatControllerSettings(actor), 1u << 14);
    }

    private static void CheckFlags(GameTestContext test, Actor actor, ICommand<uint> update, uint affected)
    {
        var flags = new GetActorControllerFlags(actor);
        var before = test.Assert.HasValue(test.Messages.Query(flags));
        var after = test.Messages.Execute(update);
        test.Assert.Equal(before & ~affected, after & ~affected);
        test.Assert.Equal(after, test.Assert.HasValue(test.Messages.Query(flags)));
    }

    [GameTest]
    [Covers(typeof(UpdateActorMotionDrivenState)), CoversNative("RE::Actor::UpdateMotionDrivenState")]
    [Covers(typeof(UpdateActor3DPosition)), CoversNative("RE::Actor::UpdateActor3DPosition")]
    [Covers(typeof(UpdateActorAlpha)), CoversNative("RE::Actor::UpdateAlpha")]
    public void SceneRefreshReturnsTheObservedNpcState(GameTestContext test)
    {
        var actor = Scenario(test, "scene");
        var motion = test.Messages.Execute(new UpdateActorMotionDrivenState(actor));
        test.Assert.Equal(motion, test.Messages.Query(new GetActorMotionState(actor)));
        var position = test.Messages.Query(new GetReferenceSnapshot(actor)).Position;
        test.Assert.Equal(position, test.Messages.Execute(new UpdateActor3DPosition(actor)));
        var alpha = test.Messages.Execute(new UpdateActorAlpha(actor));
        test.Assert.Near(alpha, test.Messages.Query(new GetActorAlpha(actor)));
    }
}
