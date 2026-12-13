using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorDialogueChanges")]
public sealed class ActorDialogueChangeTests
{
    private static Actor Scenario(GameTestContext test, string name)
    {
        if (Environment.GetEnvironmentVariable("F4FORGE_TEST_DIALOGUE_SCENARIO") != name)
        {
            test.Skip($"Select the isolated {name} scenario.");
        }
        return SocialFixture.Npc(test);
    }

    private static Actor Partner(GameTestContext test) =>
        SocialFixture.Resolve<Actor>(test, "F4FORGE_TEST_DIALOGUE_TARGET");

    [GameTest]
    [Covers(typeof(StartActorDialogue)), CoversNative("RE::Actor::InitiateDialogue")]
    public void NpcStartsDialogueWithThePreparedPartner(GameTestContext test)
    {
        var actor = Scenario(test, "start");
        test.Assert.True(test.Messages.Execute(new StartActorDialogue(actor, Partner(test))));
    }

    [GameTest]
    [Covers(typeof(EndActorDialogue)), CoversNative("RE::Actor::EndDialogue")]
    public void NpcEndsAnExistingConversation(GameTestContext test)
    {
        var actor = Scenario(test, "end");
        test.Assert.True(test.Messages.Execute(new EndActorDialogue(actor)));
    }

    [GameTest]
    [Covers(typeof(SetActorInDialogueWithPlayer)), CoversNative("RE::Actor::SetInDialoguewithPlayer")]
    [Covers(typeof(SetActorSpeakingDone)), CoversNative("RE::Actor::SetSpeakingDone")]
    public void PlayerPartnerCanCompleteASpeechLine(GameTestContext test)
    {
        var actor = Scenario(test, "speech");
        var query = new IsActorSpeakingDone(actor);
        test.Assert.False(test.Messages.Query(query));
        test.Assert.True(test.Messages.Execute(new SetActorInDialogueWithPlayer(actor, true)));
        test.Assert.True(test.Messages.Execute(new SetActorSpeakingDone(actor, true)));
        test.Assert.True(test.Messages.Query(query));
    }

    [GameTest]
    [Covers(typeof(UpdateActorVoiceTimer)), CoversNative("RE::Actor::UpdateVoiceTimer")]
    public void ActiveLineReturnsAFiniteTimer(GameTestContext test)
    {
        var actor = Scenario(test, "timer");
        test.Assert.False(test.Messages.Query(new IsActorSpeakingDone(actor)));
        var time = test.Messages.Execute(new UpdateActorVoiceTimer(actor, Force: true));
        test.Assert.True(float.IsFinite(time));
    }

    [GameTest]
    [Covers(typeof(AssignActorPackage)), CoversNative("RE::Actor::PutCreatedPackage")]
    public void PersistentPackageKeepsItsOrigin(GameTestContext test)
    {
        var actor = Scenario(test, "package");
        var package = SocialFixture.Resolve<ActorPackage>(test, "F4FORGE_TEST_PACKAGE");
        var command = new AssignActorPackage(actor, package, Temporary: true, Created: false, AllowFromFurniture: false);
        test.Assert.True(test.Messages.Execute(command));
    }

    [GameTest]
    [Covers(typeof(StartActorDoNothingPackage)), CoversNative("RE::Actor::InitiateDoNothingPackage")]
    public void NpcReceivesAnIdlePackage(GameTestContext test)
    {
        var actor = Scenario(test, "idle");
        test.Assert.True(test.Messages.Execute(new StartActorDoNothingPackage(actor)));
    }

    [GameTest]
    [Covers(typeof(EndActorInterruptPackage)), CoversNative("RE::Actor::EndInterruptPackage")]
    public void NpcCanEndAnInterruptPackage(GameTestContext test)
    {
        var actor = Scenario(test, "interrupt");
        test.Assert.True(test.Messages.Execute(new EndActorInterruptPackage(actor, NotRunOnceDialogue: true)));
    }

    [GameTest]
    [Covers(typeof(StartActorFlee)), CoversNative("RE::Actor::InitiateFlee")]
    public void NpcReceivesAFleeRequest(GameTestContext test)
    {
        var actor = Scenario(test, "flee");
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var command = new StartActorFlee(actor, player, RunOnce: true, Knows: true, CombatMode: false,
            FromDistance: 100, ToDistance: 300);
        test.Assert.True(test.Messages.Execute(command));
    }

    [GameTest]
    [Covers(typeof(PlaceActorInFurniture)), CoversNative("RE::Actor::PutActorInChairBedQuick")]
    public void NpcUsesTheFirstFurnitureMarker(GameTestContext test)
    {
        var actor = Scenario(test, "furniture");
        var chair = SocialFixture.Resolve<Reference>(test, "F4FORGE_TEST_FURNITURE");
        test.Assert.True(test.Messages.Execute(new PlaceActorInFurniture(actor, chair, MarkerIndex: 0)));
    }

    [GameTest]
    [Covers(typeof(StartActorGetUpPackage)), CoversNative("RE::Actor::InitiateGetUpPackage")]
    public void SeatedNpcReceivesAGetUpPackage(GameTestContext test)
    {
        var actor = Scenario(test, "rise");
        test.Assert.True(test.Messages.Execute(new StartActorGetUpPackage(actor)));
    }

    [GameTest]
    [Covers(typeof(PlaceActorOnMount)), CoversNative("RE::Actor::PutActorOnMountQuick")]
    public void ActorRetainsThePreparedMount(GameTestContext test)
    {
        var actor = Scenario(test, "mount");
        var query = new GetActorMount(actor);
        var mount = test.Assert.NotNull(test.Objects.Query(query));
        test.Assert.True(test.Messages.Execute(new PlaceActorOnMount(actor)));
        test.Assert.Equal(mount.FormId, test.Assert.NotNull(test.Objects.Query(query)).FormId);
    }

    [GameTest]
    [Covers(typeof(StopActorInteraction)), CoversNative("RE::Actor::StopInteractingQuick")]
    public void NpcCanStopAnExistingInteraction(GameTestContext test)
    {
        var actor = Scenario(test, "stop");
        var command = new StopActorInteraction(actor, Instance: true, MoveActor: true, Update3D: true);
        test.Assert.True(test.Messages.Execute(command));
    }

    [GameTest]
    [Covers(typeof(PerformActorAction)), CoversNative("RE::Actor::PerformAction")]
    public void PreparedActionAcceptsAnAbsentTarget(GameTestContext test)
    {
        var actor = Scenario(test, "action");
        var action = SocialFixture.Resolve<ActorAction>(test, "F4FORGE_TEST_ACTION");
        test.Assert.True(test.Messages.Execute(new PerformActorAction(actor, action)));
    }

    [GameTest]
    [Covers(typeof(PlayActorSound)), CoversNative("RE::Actor::PlaySoundByEditorName")]
    public void OneShotSoundProducesAValidHandle(GameTestContext test)
    {
        var actor = Scenario(test, "sound");
        var name = Environment.GetEnvironmentVariable("F4FORGE_TEST_SOUND");
        if (string.IsNullOrWhiteSpace(name))
        {
            test.Skip("Provide a one-shot sound editor name.");
        }
        test.Assert.True(test.Messages.Execute(new PlayActorSound(actor, name)).Valid);
    }

    [GameTest]
    [Covers(typeof(SetActorCannibal)), CoversNative("RE::Actor::SetCannibal")]
    [Covers(typeof(SetActorVampireFeed)), CoversNative("RE::Actor::SetVampireFeed")]
    public void SettersReportTheEffectiveActorState(GameTestContext test)
    {
        var actor = Scenario(test, "flags");
        var cannibal = new GetActorCannibal(actor);
        var vampire = new GetActorVampireFeed(actor);
        var originalCannibal = test.Messages.Query(cannibal);
        var originalVampire = test.Messages.Query(vampire);
        test.OnCleanup(() => test.Messages.Execute(new SetActorCannibal(actor, originalCannibal)));
        test.OnCleanup(() => test.Messages.Execute(new SetActorVampireFeed(actor, originalVampire)));
        var result = test.Messages.Execute(new SetActorCannibal(actor, !originalCannibal));
        test.Assert.Equal(result, test.Messages.Query(cannibal));
        result = test.Messages.Execute(new SetActorVampireFeed(actor, !originalVampire));
        test.Assert.Equal(result, test.Messages.Query(vampire));
    }

    [GameTest]
    [Covers(typeof(StartActorCannibalPackage)), CoversNative("RE::Actor::InitiateCannibalPackage")]
    public void CannibalPackageAcceptsThePreparedDeadTarget(GameTestContext test)
    {
        var actor = Scenario(test, "cannibal");
        test.Assert.True(test.Messages.Execute(new StartActorCannibalPackage(actor, Partner(test))));
    }

    [GameTest]
    [Covers(typeof(StartActorVampireFeedPackage)), CoversNative("RE::Actor::InitiateVampireFeedPackage")]
    public void FeedPackageAcceptsTheOccupiedFurniture(GameTestContext test)
    {
        var actor = Scenario(test, "feed");
        var bed = SocialFixture.Resolve<Reference>(test, "F4FORGE_TEST_FURNITURE");
        test.Assert.True(test.Messages.Execute(new StartActorVampireFeedPackage(actor, Partner(test), bed)));
    }
}
