using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormInstancePreviewPreservesMissingDataAndNumericValues()
    {
        var item = new Form(_channel, new FormSnapshot(55, 7, "ARMO", "", "", false, false, false));
        using var create = _channel.Register<JsonElement, BaseInstanceData?>("forms.preview_instance",
            arguments => arguments.GetProperty("formId").GetUInt32() == item.FormId
                ? new BaseInstanceData(0.5f, -1, uint.MaxValue)
                : null);
        Assert.Equal(uint.MaxValue, _channel.Execute(new PreviewObjectInstance(item))!.Health);
        Assert.Null(_channel.Execute(new PreviewObjectInstance(CreateActor(_channel))));
    }
}
