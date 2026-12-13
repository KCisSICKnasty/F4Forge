using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorDialogue")]
public sealed class ActorDialogueTests
{
    [GameTest]
    [Covers(typeof(GetActorResponse)), CoversNative("RE::Actor::GetResponseString")]
    [Covers(typeof(GetActorSpeakingArchetype)), CoversNative("RE::Actor::GetSpeakingAnimArchType")]
    [Covers(typeof(IsActorSpeakingDone)), CoversNative("RE::Actor::QSpeakingDone")]
    public void PlayerSpeechStateIsStableWithinAFrame(GameTestContext test)
    {
        CheckSpeech(test, test.Assert.NotNull(test.Objects.Query(new GetPlayer())));
    }

    [GameTest]
    public void NpcSpeechStateIsStableWithinAFrame(GameTestContext test)
    {
        CheckSpeech(test, SocialFixture.Npc(test));
    }

    private static void CheckSpeech(GameTestContext test, Actor actor)
    {
        var response = new GetActorResponse(actor);
        var done = new IsActorSpeakingDone(actor);
        var line = test.Assert.NotNull(test.Messages.Query(response));
        var completed = test.Messages.Query(done);
        var archetype = test.Objects.Query(new GetActorSpeakingArchetype(actor));
        if (archetype is not null)
        {
            test.Assert.Equal(actor.Session, archetype.Session);
            test.Assert.NotNull(test.Objects.Query(new FormById<Keyword>(archetype.FormId)));
        }
        test.Assert.Equal(line, test.Messages.Query(response));
        test.Assert.Equal(completed, test.Messages.Query(done));
    }
}
