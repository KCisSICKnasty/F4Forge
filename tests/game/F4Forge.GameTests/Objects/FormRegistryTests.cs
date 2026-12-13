using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormRegistryTests
{
    [GameTest]
    [Covers(typeof(GetFormRegistryCounts))]
    [Covers(typeof(GetFormDiagnostics))]
    [Covers(typeof(GetDefaultRecord))]
    [Covers(typeof(CompareForms))]
    [Covers(typeof(MatchesFormTypes))]
    public void RegistryAndTypePredicatesAgree(GameTestContext test)
    {
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var type = test.Messages.Query(new GetFormClassification(item));
        var counts = test.Messages.Query(new GetFormRegistryCounts());
        test.Assert.True(counts.ById > 0);
        test.Assert.Null(test.Messages.Query(new GetDefaultRecord(uint.MaxValue)));
        test.Assert.Equal(item.Snapshot.Type, test.Messages.Query(new GetFormDiagnostics(item)).Signature);
        test.Assert.True(test.Messages.Query(new MatchesFormTypes(item, 0, type.TypeId)));
        test.Assert.False(test.Messages.Query(new MatchesFormTypes(item, type.TypeId, 0, true)));
        test.Assert.Equal(0, test.Messages.Query(new CompareForms(item, item)));
    }
}
