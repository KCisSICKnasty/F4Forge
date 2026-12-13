using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormKeywordBatchesTests
{
    [GameTest]
    [Covers(typeof(KeywordByPlugin))]
    [Covers(typeof(KeywordByEditorId))]
    [Covers(typeof(GetDefaultKeyword))]
    public void TypedKeywordLookupsRejectOtherTypes(GameTestContext test)
    {
        test.Assert.Null(test.Objects.Query(new KeywordByPlugin("Fallout4.esm", VanillaForms.Stimpak)));
        test.Assert.Null(test.Objects.Query(new KeywordByEditorId("Health")));
        test.Assert.Null(test.Objects.Query(new GetDefaultKeyword(3)));
    }
}
