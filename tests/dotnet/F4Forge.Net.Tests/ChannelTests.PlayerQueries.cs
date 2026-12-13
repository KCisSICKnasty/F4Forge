using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Player;
using F4Forge.Net.Player.Camera;
using F4Forge.Net.Player.Camera.Queries;
using F4Forge.Net.Player.Queries;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void PlayerQueriesReadIndependentFlagsDifficultyAndHandle()
    {
        using var difficulty = _channel.Register<object?, int>("player.get_difficulty", _ => 6);
        using var god = _channel.Register<object?, bool>("player.is_god_mode", _ => false);
        using var immortal = _channel.Register<object?, bool>("player.is_immortal", _ => true);
        uint? handle = uint.MaxValue;
        using var registration = _channel.Register<object?, uint?>("player.get_handle", _ => handle);

        Assert.Equal(DifficultyLevel.TrueSurvival, _channel.Query(new GetPlayerDifficulty()));
        Assert.False(_channel.Query(new IsPlayerInGodMode()));
        Assert.True(_channel.Query(new IsPlayerImmortal()));
        Assert.Equal(handle, _channel.Query(new GetPlayerHandle()));
        handle = null;
        Assert.Null(_channel.Query(new GetPlayerHandle()));
    }

    [Fact]
    public void PlayerCameraQueriesCopyTransformsAndDistinguishAFailedPosition()
    {
        using var position = _channel.Register<JsonElement, Position?>("player.camera.get_position", input =>
            input.GetProperty("addPlayerPosition").GetBoolean() ? new Position(4, 5, 6) : null);
        using var translation = _channel.Register<object?, Position>("player.camera.get_translation",
            _ => new Position(-1, 0, 2));
        using var rotation = _channel.Register<object?, object>("player.camera.get_rotation",
            _ => new { w = 0.5f, x = -0.5f, y = 0.5f, z = -0.5f });
        var root = new WorldCameraSnapshot(new Position(1, 2, 3), 1.5f, 1024, false);
        using var world = _channel.Register<object?, WorldCameraSnapshot>("player.camera.get_world_root", _ => root);

        Assert.Equal(new Position(4, 5, 6), _channel.Query(new GetCameraPosition()));
        Assert.Null(_channel.Query(new GetCameraPosition(false)));
        Assert.Equal(new Position(-1, 0, 2), _channel.Query(new GetCameraTranslation()));
        Assert.Equal(new CameraRotation(0.5f, -0.5f, 0.5f, -0.5f), _channel.Query(new GetCameraRotation()));
        Assert.Equal(root, _channel.Query(new GetWorldRootCamera()));
    }

    [Fact]
    public void PlayerCameraQueriesValidateStateIndicesBeforeTransport()
    {
        using var current = _channel.Register<object?, int>("player.camera.get_current_state", _ => 0);
        using var state = _channel.Register<JsonElement, object?>("player.camera.get_state", input =>
            input.GetProperty("state").GetInt32() == 12 ? new { state = 12, active = false } : null);
        using var equal = _channel.Register<JsonElement, bool>("player.camera.is_state",
            input => input.GetProperty("state").GetInt32() == 0);

        Assert.Equal(CameraState.FirstPerson, _channel.Query(new GetCurrentCameraState()));
        Assert.Equal(new CameraStateSnapshot(CameraState.Dialogue, false),
            _channel.Query(new GetCameraState(CameraState.Dialogue)));
        Assert.Null(_channel.Query(new GetCameraState(CameraState.Free)));
        Assert.True(_channel.Query(new IsCameraState(CameraState.FirstPerson)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new GetCameraState((CameraState)13)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Query(new IsCameraState((CameraState)(-1))));
    }
}
