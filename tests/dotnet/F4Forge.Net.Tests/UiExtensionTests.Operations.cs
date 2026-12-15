using System.Text.Json;
using F4Forge.Net.Input;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Commands;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Tests;

public sealed partial class UiExtensionTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FormFacadesAndDirectOperationsShareValidationAndPayloads(bool binary)
    {
        await using var fixture = new Fixture(binary);
        var globals = new GameGlobals(fixture.Context);
        var writes = 0;
        using var write = fixture.Channel.Register<JsonElement, bool>("forms.global.write", request =>
        {
            Assert.Equal("Example.esp", request.GetProperty("plugin").GetString());
            Assert.Equal(123, request.GetProperty("localId").GetInt32());
            Assert.Equal(4.5f, request.GetProperty("value").GetSingle());
            writes++;
            return true;
        });
        using var read = fixture.Channel.Register<JsonElement, float>("forms.global.read", request =>
        {
            Assert.Empty(request.GetProperty("plugin").GetString()!);
            Assert.Equal(0xff000014u, request.GetProperty("localId").GetUInt32());
            return 5f;
        });

        await globals.WriteAsync("Example.esp", 123, 4.5f);
        Assert.Equal(5f, await globals.ReadAsync("", 0xff000014u));
        var messages = fixture.Context.Messages;
        Assert.Throws<ArgumentOutOfRangeException>(() => messages.Execute(new SetGlobalValue("Example.esp", 0x1000000, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => messages.Execute(new SetGlobalValue("Example.esp", 123, float.NaN)));
        Assert.Throws<ArgumentException>(() => messages.Query(new GetFormDescription("../Example.esp", 123)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GameInput(fixture.Context).ReadController(-1));
        Assert.Equal(1, writes);
    }
}
