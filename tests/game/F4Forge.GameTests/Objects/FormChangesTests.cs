using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormChangesTests
{
    [GameTest]
    [Covers(typeof(GetBaseInstanceData))]
    [Covers(typeof(GetFormDesirability))]
    public void InspectBoundObjectValues(GameTestContext test)
    {
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var player = test.Assert.NotNull(test.Objects.Query(new FormById<Actor>(VanillaForms.Player)));
        var data = test.Messages.Query(new GetBaseInstanceData(item));
        test.Assert.True(data is null || float.IsFinite(data.Weight));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetFormDesirability(item, player))));
    }
}
