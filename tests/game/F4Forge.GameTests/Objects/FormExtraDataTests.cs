using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormExtraDataTests
{
    [GameTest]
    [Covers(typeof(GetReferenceExtraData))]
    [Covers(typeof(HasReferenceExtraData))]
    public void PlayerExtraTypesArePresent(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new FormById<Reference>(VanillaForms.Player)));
        var extras = test.Messages.Query(new GetReferenceExtraData(player));
        foreach (var type in extras.Types)
        {
            test.Assert.True(test.Messages.Query(new HasReferenceExtraData(player, type)));
        }
    }
}
