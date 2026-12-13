using F4Forge.Net.Game.Time.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Game;

[GameTestSuite("GameTime")]
public sealed class GameTimeTests
{
    [GameTest]
    [Covers(typeof(GetAiTimer)), CoversNative("RE::AITimer::fTimer")]
    [Covers(typeof(GetGlobalTimeMultiplier)), CoversNative("RE::BSTimer::QGlobalTimeMultiplier")]
    [Covers(typeof(GetGlobalTimeMultiplierTarget)), CoversNative("RE::BSTimer::QGlobalTimeMultiplierTarget")]
    public void TimersReturnFiniteValues(GameTestContext test)
    {
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetAiTimer())));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetGlobalTimeMultiplier())));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetGlobalTimeMultiplierTarget())));
    }

    [GameTest]
    [CoversNative("RE::Calendar::GetSingleton")]
    [Covers(typeof(GetHoursPassed)), CoversNative("RE::Calendar::GetHoursPassed")]
    [Covers(typeof(GetMonth)), CoversNative("RE::Calendar::GetMonth")]
    public void CalendarReturnsElapsedHoursAndAZeroBasedMonth(GameTestContext test)
    {
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetHoursPassed())));
        test.Assert.True(test.Messages.Query(new GetMonth()) < 12);
    }
}
