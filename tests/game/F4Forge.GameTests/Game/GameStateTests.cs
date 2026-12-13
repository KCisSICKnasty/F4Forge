using F4Forge.Net.Game.State.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Game;

[GameTestSuite("GameState")]
public sealed class GameStateTests
{
    [GameTest]
    [Covers(typeof(IsGameDataLoaded)), CoversNative("RE::Main::QGameDataLoaded")]
    [Covers(typeof(ShouldGameSystemsUpdate)), CoversNative("RE::Main::QGameSystemsShouldUpdate")]
    public void LoadedGameReportsStableUpdateStateWithinAFrame(GameTestContext test)
    {
        test.Assert.True(test.Messages.Query(new IsGameDataLoaded()));
        var update = new ShouldGameSystemsUpdate();
        test.Assert.Equal(test.Messages.Query(update), test.Messages.Query(update));
    }
}
