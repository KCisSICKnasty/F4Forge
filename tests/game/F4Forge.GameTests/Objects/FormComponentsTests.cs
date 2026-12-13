using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormComponentsTests
{
    [GameTest]
    [Covers(typeof(GetFormComponents))]
    [Covers(typeof(GetFormNumericId))]
    [Covers(typeof(FormByNumericId<>))]
    public void BaseGameNumericIdResolvesTheOriginalRecord(GameTestContext test)
    {
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var id = test.Messages.Query(new GetFormNumericId(item));
        test.Assert.False(id.IsCreated);
        var resolved = test.Assert.NotNull(test.Objects.Query(new FormByNumericId<Form>(id.Value)));
        test.Assert.Equal(item.FormId, resolved.FormId);
        var components = test.Messages.Query(new GetFormComponents(item));
        test.Assert.True(components.PreviewComponentType.HasValue || !components.TransformId.HasValue);
    }
}
