using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player;
using F4Forge.Net.Player.Camera;
using F4Forge.Net.Player.Camera.Commands;
using F4Forge.Net.Player.Commands;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public async Task PlayerCameraCommandsKeepTargetsScopedToTheOwningPlugin()
    {
        var actor = CreateActor(_channel);
        var other = CreateActor(_channel, 21);
        var foreign = new NativeChannel(_channelBinding);
        var root = new SetCameraRoot(actor);
        var furniture = new StartFurnitureMode(actor);
        Assert.Throws<ArgumentException>(() => foreign.Execute(new InitiateSpectator(actor)));
        Assert.Throws<ArgumentException>(() => foreign.Execute(furniture));
        Assert.Throws<ArgumentException>(() => _channel.Execute(root with { Target = other }));
        Assert.Throws<ArgumentException>(() => _channel.Execute(furniture with { Form = other }));

        bool Inspect(JsonElement input)
        {
            Assert.Equal(actor.FormId, input.GetProperty("formId").GetUInt32());
            Assert.Equal(actor.Session, input.GetProperty("session").GetUInt64());
            Assert.Equal(2, input.EnumerateObject().Count());
            return true;
        }

        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var spectator = _channel.Register<JsonElement, bool>("player.initiate_spectator", Inspect);
        using var setRoot = _channel.Register<JsonElement, bool>("player.camera.set_root", Inspect);
        using var startFurniture = _channel.Register<JsonElement, bool>("player.camera.start_furniture", Inspect);
        using var visibility = _channel.Register<JsonElement, bool>("player.show_first_person",
            input => input.GetProperty("show").GetBoolean());
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var player = new GamePlayer(context);
        var scopedActor = new Form(context.Messages, actor.Snapshot).As<Actor>();
        await Assert.ThrowsAsync<ArgumentException>(() => player.InitiateSpectatorAsync(actor));
        Assert.True(await player.InitiateSpectatorAsync(scopedActor));
        Assert.True(await player.ShowFirstPersonAsync(true));
        Assert.True(_channel.Execute(root));
        Assert.True(_channel.Execute(furniture));
    }

    [Fact]
    public void PlayerCameraStackPreservesNullAndStateZero()
    {
        using var push = _channel.Register<JsonElement, int>("player.camera.push_state",
            input => input.GetProperty("state").GetInt32());
        using var pop = _channel.Register<object?, int?>("player.camera.pop_state", _ => null);
        using var set = _channel.Register<JsonElement, bool>("player.camera.set_state",
            input => input.GetProperty("state").GetInt32() == 8);

        Assert.Equal(CameraState.FirstPerson, _channel.Execute(new PushCameraState(CameraState.FirstPerson)));
        Assert.Null(_channel.Execute(new PopCameraState()));
        Assert.True(_channel.Execute(new SetCameraState(CameraState.ThirdPerson)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new PushCameraState((CameraState)13)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new SetCameraState((CameraState)(-1))));
    }

    [Fact]
    public void PlayerCameraCommandsPreserveModeFlagsAndValidateFov()
    {
        using var fov = _channel.Register<JsonElement, bool>("player.camera.set_fov",
            input => input.GetProperty("degrees").GetSingle() == 80.25f);
        using var enabled = _channel.Register<JsonElement, bool>("player.camera.set_enabled",
            input => !input.GetProperty("enabled").GetBoolean());
        using var start = _channel.Register<JsonElement, bool>("player.camera.start_pipboy",
            input => input.GetProperty("force").GetBoolean());
        using var stop = _channel.Register<object?, bool>("player.camera.stop_pipboy", input => input is null);
        using var toggle = _channel.Register<JsonElement, bool>("player.camera.toggle_free",
            input => !input.GetProperty("freezeTime").GetBoolean());
        using var update = _channel.Register<object?, bool>("player.camera.update", input => input is null);

        foreach (var invalid in new[] { 0f, 180f, float.NaN, float.PositiveInfinity })
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new SetCameraFov(invalid)));
        }
        Assert.True(_channel.Execute(new SetCameraFov(80.25f)));
        Assert.True(_channel.Execute(new SetCameraEnabled(false)));
        Assert.True(_channel.Execute(new StartPipboyMode(true)));
        Assert.True(_channel.Execute(new StopPipboyMode()));
        Assert.True(_channel.Execute(new ToggleFreeCameraMode(false)));
        Assert.True(_channel.Execute(new UpdateCamera()));
    }
}
