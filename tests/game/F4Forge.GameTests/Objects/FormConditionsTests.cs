using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormConditionsTests
{
    [GameTest]
    [Covers(typeof(GetFormConditions))]
    [Covers(typeof(CheckFormConditions))]
    public void EmptyRecipeConditionsPassForPlayer(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new FormById<Reference>(VanillaForms.Player)));
        var page = test.Messages.QueryPage(new FormsByType<Form>("COBJ", Limit: 256));
        foreach (var recipe in page.Items)
        {
            if (test.Messages.Query(new GetFormConditions(recipe)).Count == 0)
            {
                test.Assert.True(test.Messages.Query(new CheckFormConditions(recipe, player, player)));
                return;
            }
        }
        test.Skip("No empty recipe condition list was available on the first page.");
    }
}
