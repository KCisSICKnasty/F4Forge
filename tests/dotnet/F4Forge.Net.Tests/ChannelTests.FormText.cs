using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Objects.Commands;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormTextPreservesUnicodeAndMissingComponents()
    {
        var form = CreateActor(_channel);
        var text = new FormText("Имя Ω", null, "", "Example", 7, "");
        using var read = _channel.Register<JsonElement, FormText>("forms.text", _ => text);
        using var write = _channel.Register<JsonElement, string>("forms.set_full_name",
            arguments => arguments.GetProperty("name").GetString()!);

        Assert.Equal(text, _channel.Query(new GetFormText(form)));
        Assert.Equal(text.FullName, _channel.Execute(new SetFormFullName(form, text.FullName)));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetFormFullName(form, "a\0b")));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetFormFullName(form, new string('Ж', 2049))));
    }
}
