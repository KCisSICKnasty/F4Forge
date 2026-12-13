using F4Forge.Net.Actors;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Events;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorCombatChanges")]
public sealed class ActorCombatChangeTests
{
    private static Actor Scenario(GameTestContext test, string name)
    {
        if (Environment.GetEnvironmentVariable("F4FORGE_TEST_COMBAT_SCENARIO") != name)
        {
            test.Skip($"Select the isolated {name} scenario.");
        }
        var actor = SocialFixture.Npc(test);
        test.Assert.True((actor.FormId >> 24) == 0xFF, "Use a runtime-created disposable NPC.");
        test.Assert.Equal(ActorLifeState.Alive, test.Messages.Query(new GetActorLifeState(actor)));
        return actor;
    }

    [GameTest]
    [Covers(typeof(SetActorBeenAttacked)), CoversNative("RE::Actor::SetBeenAttacked")]
    [Covers(typeof(StartActorPowerAttackCooldown)), CoversNative("RE::Actor::StartPowerAttackCoolDown")]
    public void NpcReportsTheEffectiveFlagAndCooldown(GameTestContext test)
    {
        var actor = Scenario(test, "flags");
        var coolingDown = test.Messages.Execute(new StartActorPowerAttackCooldown(actor));
        test.Assert.Equal(coolingDown, test.Messages.Query(new IsActorPowerAttackCoolingDown(actor)));
        var flag = new HasActorBeenAttacked(actor);
        var original = test.Messages.Query(flag);
        test.OnCleanup(() => test.Messages.Execute(new SetActorBeenAttacked(actor, original)));
        test.Assert.Equal(!original, test.Messages.Execute(new SetActorBeenAttacked(actor, !original)));
        test.Assert.Equal(!original, test.Messages.Query(flag));
    }

    [GameTest]
    [Covers(typeof(ClearActorAttackStates)), CoversNative("RE::Actor::ClearAttackStates")]
    [Covers(typeof(ExitActorCover)), CoversNative("RE::Actor::ExitCover")]
    [Covers(typeof(StopActorCombat)), CoversNative("RE::Actor::StopCombat")]
    public void ActiveCombatCanBeStopped(GameTestContext test)
    {
        var actor = Scenario(test, "stop");
        var combat = new IsActorInCombat(actor);
        test.Assert.True(test.Messages.Query(combat));
        test.Assert.True(test.Messages.Execute(new ClearActorAttackStates(actor)));
        test.Assert.True(test.Messages.Execute(new ExitActorCover(actor)));
        test.Assert.True(test.Messages.Execute(new StopActorCombat(actor)));
        test.Assert.False(test.Messages.Query(combat));
    }

    [GameTest]
    [Covers(typeof(SetActorLifeState)), CoversNative("RE::Actor::SetLifeState")]
    public void RestraintCanBeReversed(GameTestContext test)
    {
        var actor = Scenario(test, "restrain");
        var state = new GetActorLifeState(actor);
        var restore = new SetActorLifeState(actor, ActorLifeState.Restrained, ActorLifeState.Alive);
        test.OnCleanup(() =>
        {
            if (test.Messages.Query(state) == ActorLifeState.Restrained)
            {
                test.Messages.Execute(restore);
            }
        });
        var restrain = new SetActorLifeState(actor, ActorLifeState.Alive, ActorLifeState.Restrained);
        test.Assert.Equal(ActorLifeState.Restrained, test.Messages.Execute(restrain));
        test.Assert.Equal(ActorLifeState.Restrained, test.Messages.Query(state));
        test.Assert.Equal(ActorLifeState.Alive, test.Messages.Execute(restore));
        test.Assert.Equal(ActorLifeState.Alive, test.Messages.Query(state));
    }

    [GameTest(TimeoutSeconds = 15)]
    [Covers(typeof(RequestActorDeath)), CoversNative("RE::Actor::KillImpl")]
    [Covers(typeof(ResurrectActor)), CoversNative("RE::Actor::Resurrect")]
    [Covers(typeof(ActorDiedEvent))]
    public Task DeathPrecedesResurrectionAndInventoryIsKept(GameTestContext test)
    {
        return CheckDeathAndRestoration(test, "death", actor => new RequestActorDeath(actor, null, 1));
    }

    [GameTest(TimeoutSeconds = 15)]
    [Covers(typeof(HandleActorHealthDamage)), CoversNative("RE::Actor::HandleHealthDamage")]
    public Task NonpositiveHealthCanCompleteDeath(GameTestContext test)
    {
        return CheckDeathAndRestoration(test, "health", actor =>
        {
            var health = test.Assert.NotNull(test.Objects.Query(new FormByEditorId<ActorValue>("Health")));
            test.Assert.True(test.Messages.Query(new GetActorValue(actor, health)) <= 0);
            return new HandleActorHealthDamage(actor, null, 1);
        });
    }

    private static async Task CheckDeathAndRestoration(
        GameTestContext test,
        string scenario,
        Func<Actor, ICommand<ActorDeathStatus>> command)
    {
        var actor = await test.Game(() => Scenario(test, scenario));
        var item = await test.Game(() =>
            test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak))));
        var count = new GetItemCount(actor, item);
        var before = await test.Game(() => test.Assert.HasValue(test.Messages.Query(count)));
        test.Assert.True(before > 0, "Give the disposable NPC at least one stimpak.");
        var events = 0;
        using var subscription = test.Events.Subscribe<ActorDiedEvent>(ActorDiedEvent.EventName, notification =>
        {
            if (notification.ActorFormId == actor.FormId)
            {
                Interlocked.Increment(ref events);
            }
        });
        var died = test.ExpectEvent<ActorDiedEvent>(notification => notification.ActorFormId == actor.FormId);
        var status = await test.Game(() => test.Messages.Execute(command(actor)));
        test.Assert.True(status.Queued || status.LifeState is ActorLifeState.Dying or ActorLifeState.Dead);
        var notification = await died;
        test.Assert.False(notification.IsPlayer);
        await test.Game(() =>
        {
            var state = new GetActorLifeState(actor);
            test.Assert.Equal(ActorLifeState.Dead, test.Messages.Query(state));
            var restore = new ResurrectActor(actor, ResetInventory: false, Attach3D: true);
            test.Assert.Equal(ActorLifeState.Alive, test.Messages.Execute(restore));
            test.Assert.Equal(ActorLifeState.Alive, test.Messages.Query(state));
            test.Assert.Equal(before, test.Assert.HasValue(test.Messages.Query(count)));
        });
        test.Assert.Equal(1, Volatile.Read(ref events));
    }
}
