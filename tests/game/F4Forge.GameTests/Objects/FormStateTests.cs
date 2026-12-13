using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;
using F4Forge.Net.Player.Queries;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormStateTests
{
    [GameTest]
    [Covers(typeof(GetFormState))]
    [Covers(typeof(GetFormClassification))]
    [Covers(typeof(GetObjectState))]
    public void PlayerReferenceAndBaseHaveDifferentTypes(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var playerBase = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(7)));
        var type = test.Messages.Query(new GetFormClassification(player));
        test.Assert.True(type.IsPlayerReference);
        test.Assert.True(type.IsActor);
        test.Assert.True(type.IsReference);
        test.Assert.True(test.Messages.Query(new GetFormClassification(playerBase)).IsPlayer);
        test.Assert.False(test.Messages.Query(new GetFormState(player)).IsDeleted);
        test.Assert.Null(test.Messages.Query(new GetObjectState(player)));
        test.Assert.NotNull(test.Messages.Query(new GetObjectState(playerBase)));
    }
}
