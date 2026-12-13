using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void FormFilesDistinguishZeroLightAndMissingIndices()
    {
        var file = new GameFile("Тест.esl", true, true, 254, 4095);
        using var loaded = _channel.Register<JsonElement, GameFile?>("forms.loaded_file", arguments =>
        {
            if (!arguments.GetProperty("light").GetBoolean())
            {
                return null;
            }
            Assert.Equal(4095, arguments.GetProperty("index").GetInt32());
            return file;
        });
        using var lookup = _channel.Register<JsonElement, GameFile>("forms.file", arguments =>
        {
            Assert.Equal(file.Name, arguments.GetProperty("plugin").GetString());
            return file;
        });
        using var source = _channel.Register<JsonElement, FormSource>("forms.source",
            _ => new FormSource(file, null, null, null, 0));
        Assert.Equal(file, _channel.Query(new GetGameFile(file.Name)));
        Assert.Equal(file, _channel.Query(new GetLoadedGameFile(4095, true)));
        Assert.Null(_channel.Query(new GetLoadedGameFile(0)));
        Assert.Equal(0U, _channel.Query(new GetFormSource(CreateActor(_channel))).LocalId);
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetGameFile("../invalid.esp")));
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetGameFile(new string('Ж', 131))));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetLoadedGameFile(254)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetLoadedGameFile(4096, true)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new IsFormIdInUse(0)));
    }
}
