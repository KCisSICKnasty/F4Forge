using F4Forge.Net.Game.Awards.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Game;

[GameTestSuite("GameAwards")]
public sealed class GameAwardsTests
{
    [GameTest]
    [CoversNative("RE::BSAwardsSystemUtility::GetSingleton")]
    [Covers(typeof(IsUltimateAwardEarned)), CoversNative("RE::BSAwardsSystemUtility::DoGetUltimateAwardEarned")]
    public void UltimateStatusCanBeReadWithoutChangingAwards(GameTestContext test)
    {
        var query = new IsUltimateAwardEarned();
        test.Assert.Equal(test.Messages.Query(query), test.Messages.Query(query));
    }
}
