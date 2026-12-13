using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormExtraDataPreservesMissingValuesAndValidatesTypeBounds()
    {
        var owner = CreateActor(_channel);
        using var extras = _channel.Register<JsonElement, object>("forms.reference_extras",
            _ => new { Types = new[] { 1, 213 }, DisplayName = "Ω" });
        using var has = _channel.Register<JsonElement, bool>("forms.has_reference_extra",
            arguments => arguments.GetProperty("typeId").GetByte() == 213);

        var result = _channel.Query(new GetReferenceExtraData(owner));
        Assert.Equal(new byte[] { 1, 213 }, result.Types);
        Assert.Equal("Ω", result.DisplayName);
        Assert.Null(result.PrimitiveType);
        Assert.True(_channel.Query(new HasReferenceExtraData(owner, 213)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new HasReferenceExtraData(owner, 214)));
    }
}
