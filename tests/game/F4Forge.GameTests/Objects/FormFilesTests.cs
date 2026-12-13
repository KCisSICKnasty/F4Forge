using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormFilesTests
{
    [GameTest]
    [Covers(typeof(GetFormSource))]
    [Covers(typeof(GetGameFile))]
    [Covers(typeof(GetLoadedGameFile))]
    [Covers(typeof(IsFormIdInUse))]
    public void BaseGameFileRoundTrips(GameTestContext test)
    {
        var file = test.Assert.NotNull(test.Messages.Query(new GetGameFile("Fallout4.esm")));
        test.Assert.Equal(file, test.Messages.Query(new GetLoadedGameFile(0)));
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        var source = test.Messages.Query(new GetFormSource(item));
        test.Assert.Equal(file, source.Origin);
        test.Assert.Equal<uint?>(item.FormId, source.LocalId);
        test.Assert.True(test.Messages.Query(new IsFormIdInUse(item.FormId)));
    }
}
