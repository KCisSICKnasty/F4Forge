using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormKeywordsTests
{
    [GameTest]
    [Covers(typeof(GetKeywordSlots))]
    [Covers(typeof(GetKeywordIndex))]
    public void StimpakKeywordSlotsRoundTrip(GameTestContext test)
    {
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var slots = test.Messages.Query(new GetKeywordSlots(item, uint.MaxValue));
        test.Assert.Null(slots.KeywordId);
        var keywords = test.Messages.Query(new GetKeywords(item));
        test.Assert.True(slots.Count >= keywords.Count);
        foreach (var id in keywords)
        {
            var keyword = test.Assert.NotNull(test.Objects.Query(new FormById<Keyword>(id)));
            var index = test.Messages.Query(new GetKeywordIndex(item, keyword));
            test.Assert.True(index.HasValue);
            test.Assert.Equal<uint?>(id, test.Messages.Query(new GetKeywordSlots(item, index!.Value)).KeywordId);
        }
    }
}
