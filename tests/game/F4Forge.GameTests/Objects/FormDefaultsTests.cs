using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("Objects")]
public sealed class FormDefaultsTests
{
    [GameTest]
    [Covers(typeof(GetDefaultObject<>))]
    [Covers(typeof(GetDefaultObjectSlot))]
    [Covers(typeof(GetFormFactory))]
    public void DefaultCurrencyHasARegisteredFactory(GameTestContext test)
    {
        const ushort currency = 3;
        var item = test.Assert.NotNull(test.Objects.Query(new GetDefaultObject<Form>(currency)));
        var type = test.Messages.Query(new GetFormClassification(item));
        var slot = test.Messages.Query(new GetDefaultObjectSlot(currency));
        test.Assert.True(slot.Name.Length > 0);
        var factory = test.Assert.NotNull(test.Messages.Query(new GetFormFactory(type.TypeId)));
        test.Assert.Equal(type.TypeId, factory.TypeId);
    }
}
