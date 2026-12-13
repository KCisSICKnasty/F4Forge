using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Commands;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormExtraComparisonTests
{
    [GameTest]
    [Covers(typeof(CompareReferenceExtras))]
    [Covers(typeof(CompareReferenceExtra))]
    public void ComparingTheSameListReturnsNoResult(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new FormById<Reference>(VanillaForms.Player)));
        test.Assert.True(test.Messages.Query(new CompareReferenceExtras(player, player)) is null);
        test.Assert.True(test.Messages.Query(new CompareReferenceExtra(player, player, 1)) is null);
    }

    [GameTest]
    [Covers(typeof(SetReferenceSpline))]
    [Covers(typeof(RefreshReferenceInstanceName))]
    public void MissingExtrasPreventEdits(GameTestContext test)
    {
        const byte objectInstance = 53;
        const byte bendableSplineParams = 180;
        var player = test.Assert.NotNull(test.Objects.Query(new FormById<Reference>(VanillaForms.Player)));
        if (test.Messages.Query(new HasReferenceExtraData(player, objectInstance)) ||
            test.Messages.Query(new HasReferenceExtraData(player, bendableSplineParams)))
        {
            test.Skip("This player already owns an extra that the test would edit.");
            return;
        }
        test.Assert.False(test.Messages.Execute(new SetReferenceSpline(player, 1, 0)));
        test.Assert.False(test.Messages.Execute(new RefreshReferenceInstanceName(player)));
    }
}
