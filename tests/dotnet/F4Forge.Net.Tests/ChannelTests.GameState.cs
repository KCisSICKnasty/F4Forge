using System.Text.Json;
using F4Forge.Net.Game.State;
using F4Forge.Net.Game.State.Commands;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public async Task GameStatePreservesIndependentFlagsAndThePositionHandlerResult()
    {
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var loaded = _channel.Register<object?, bool>("game.state.is_data_loaded", _ => true);
        using var update = _channel.Register<object?, bool>("game.state.should_systems_update", _ => false);
        using var process = _channel.Register<JsonElement, int>("game.state.process_player_position", input =>
        {
            Assert.Equal(2, input.GetProperty("phase").GetInt32());
            Assert.True(input.GetProperty("noLoadScreen").GetBoolean());
            return 1;
        });
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var state = new GameState(context);

        Assert.True(await state.IsGameDataLoadedAsync());
        Assert.False(await state.ShouldGameSystemsUpdateAsync());
        Assert.Equal(EventNotifyControl.Stop,
            await state.ProcessPlayerPositionAsync(PlayerPositionPhase.PostUpdatePackages, noLoadScreen: true));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void GameStateRejectsUnknownPositionPhases(int phase)
    {
        var command = new ProcessPlayerPosition((PlayerPositionPhase)phase, false);
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(command));
    }
}
