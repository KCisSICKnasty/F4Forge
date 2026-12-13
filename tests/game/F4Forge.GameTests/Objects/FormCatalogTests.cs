using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormCatalogTests
{
    [GameTest]
    [Covers(typeof(GetFormTypes))]
    [Covers(typeof(GetGameFileIndices))]
    [Covers(typeof(GetCollectedKeywords))]
    public void BaseGameCatalogMatchesTheStimpak(GameTestContext test)
    {
        var indices = test.Messages.Query(new GetGameFileIndices("Fallout4.esm"));
        test.Assert.Equal<byte?>(0, indices.LoadedIndex);
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var types = test.Messages.Query(new GetFormTypes());
        var type = test.Messages.Query(new GetFormClassification(item));
        test.Assert.True(types.Any(entry => entry.Id == type.TypeId && entry.Signature == item.Snapshot.Type));
        var collected = test.Messages.Query(new GetCollectedKeywords(item));
        test.Assert.True(collected.All(id => id != 0));
    }
}
