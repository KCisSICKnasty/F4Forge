using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormTextTests
{
    [GameTest]
    [Covers(typeof(GetFormText))]
    public void StimpakTextMatchesTheLookup(GameTestContext test)
    {
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var text = test.Messages.Query(new GetFormText(item));
        test.Assert.Equal(item.Snapshot.Name, text.FullName);
        test.Assert.Equal(item.Snapshot.EditorId, text.EditorId);
    }
}
