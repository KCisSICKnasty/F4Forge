using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormExtraComparisonPreservesBothResultsAndRejectsInvalidTypes()
    {
        var left = CreateActor(_channel);
        var right = CreateActor(_channel, 21);
        using var entry = _channel.Register<JsonElement, ExtraComparison?>("forms.compare_extra", arguments =>
        {
            Assert.Equal(right.FormId, arguments.GetProperty("otherId").GetUInt32());
            return arguments.GetProperty("typeId").GetByte() == 213 ? new ExtraComparison(true, false) : null;
        });
        using var list = _channel.Register<JsonElement, bool?>("forms.compare_extras", _ => false);
        Assert.False(_channel.Query(new CompareReferenceExtras(left, right)));
        var query = new CompareReferenceExtra(left, right, 213);
        Assert.Equal(new ExtraComparison(true, false), _channel.Query(query));
        Assert.Null(_channel.Query(query with { TypeId = 1 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(query with { TypeId = 0 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(query with { TypeId = 214 }));
        Assert.Throws<ArgumentException>(() => _channel.Query(query with { Left = right }));
    }

    [Fact]
    public void FormExtraComparisonEditsValidateGeometryAndKeepFalseDistinctFromMissing()
    {
        var owner = CreateActor(_channel);
        using var spline = _channel.Register<JsonElement, bool>("forms.set_spline", arguments =>
            arguments.TryGetProperty("detachedEnd", out var end) && end.ValueKind == JsonValueKind.False &&
            arguments.GetProperty("halfExtents").GetProperty("z").GetSingle() == 3);
        using var refresh = _channel.Register<JsonElement, bool>("forms.refresh_instance_name",
            arguments => arguments.GetProperty("formId").GetUInt32() == owner.FormId);
        var update = new SetReferenceSpline(owner, 1, 0);
        Assert.False(_channel.Execute(update));
        Assert.True(_channel.Execute(update with { HalfExtents = new Position(1, 2, 3), DetachedEnd = false }));
        Assert.True(_channel.Execute(new RefreshReferenceInstanceName(owner)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(update with { Thickness = -1 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(update with { Slack = float.NaN }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(update with { HalfExtents = new Position(0, float.PositiveInfinity, 0) }));
    }
}
