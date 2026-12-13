using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormInstanceTests
{
    [GameTest]
    [Covers(typeof(PreviewObjectInstance))]
    public void PreviewDoesNotEditTheBaseInstance(GameTestContext test)
    {
        var page = test.Messages.QueryPage(new FormsByType<Form>("ARMO", Limit: 16));
        foreach (var item in page.Items)
        {
            var before = test.Messages.Query(new GetBaseInstanceData(item));
            if (before is null)
            {
                continue;
            }
            var preview = test.Messages.Execute(new PreviewObjectInstance(item));
            test.Assert.Equal(before, test.Messages.Query(new GetBaseInstanceData(item)));
            if (preview is not null)
            {
                test.Assert.True(float.IsFinite(preview.Weight));
                return;
            }
        }
        test.Skip("No armor on this page supports a temporary instance.");
    }
}
