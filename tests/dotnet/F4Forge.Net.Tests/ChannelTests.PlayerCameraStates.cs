using System.Text.Json;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Camera;
using F4Forge.Net.Player.Camera.Commands;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public async Task PlayerCameraStateCallbacksCheckTheExpectedStateAndReturnTheProposedTransition()
    {
        var checks = 0;
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ =>
        {
            checks++;
            return true;
        });
        using var begin = _channel.Register<JsonElement, bool>("player.camera.begin_state",
            input => input.GetProperty("state").GetInt32() == 8);
        using var end = _channel.Register<JsonElement, bool>("player.camera.end_state",
            input => input.GetProperty("state").GetInt32() == 8);
        using var update = _channel.Register<JsonElement, int?>("player.camera.update_state",
            input => input.GetProperty("state").GetInt32() == 8 ? 0 : null);
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var camera = new GameCamera(context);

        Assert.True(await camera.BeginCameraStateAsync(CameraState.ThirdPerson));
        Assert.Equal(CameraState.FirstPerson, await camera.UpdateCameraStateAsync(CameraState.ThirdPerson));
        Assert.Null(await camera.UpdateCameraStateAsync(CameraState.FirstPerson));
        Assert.True(await camera.EndCameraStateAsync(CameraState.ThirdPerson));
        Assert.Equal(4, checks);
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new BeginCameraState((CameraState)13)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new UpdateCameraState((CameraState)13)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new EndCameraState((CameraState)13)));
    }

    [Fact]
    public async Task PlayerCameraThirdPersonForwardsBothAxesAndIndependentFlags()
    {
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var read = _channel.Register<object?, bool>("player.camera.get_free_rotation", _ => false);
        using var set = _channel.Register<JsonElement, bool>("player.camera.set_free_rotation",
            input => input.GetProperty("enabled").GetBoolean() && !input.GetProperty("modifyRotation").GetBoolean());
        using var draw = _channel.Register<JsonElement, bool>("player.camera.process_weapon_drawn_change",
            input => input.GetProperty("drawn").GetBoolean());
        using var look = _channel.Register<JsonElement, bool>("player.camera.handle_look_input",
            input => input.GetProperty("x").GetSingle() == 0.25f && input.GetProperty("y").GetSingle() == -0.5f);
        using var rotate = _channel.Register<object?, bool>("player.camera.update_rotation", input => input is null);
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var camera = new GameCamera(context);

        Assert.False(await camera.GetFreeRotationModeAsync());
        Assert.True(await camera.SetFreeRotationModeAsync(true, false));
        Assert.True(await camera.ProcessCameraWeaponDrawnChangeAsync(true));
        Assert.True(await camera.HandleCameraLookInputAsync(0.25f, -0.5f));
        Assert.True(await camera.UpdateCameraRotationAsync());
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new HandleCameraLookInput(float.NaN, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new HandleCameraLookInput(0, float.NegativeInfinity)));
    }
}
