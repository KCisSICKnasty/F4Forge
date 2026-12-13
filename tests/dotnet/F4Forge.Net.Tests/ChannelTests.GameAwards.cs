using System.Text.Json;
using F4Forge.Net.Game.Awards;
using F4Forge.Net.Game.Awards.Commands;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public async Task GameAwardsSendsOnlyExplicitCommandsToTheProvider()
    {
        var calls = new List<string>();
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var query = _channel.Register<object?, bool>("game.awards.is_ultimate_earned", _ => false);
        using var unlock = _channel.Register<JsonElement, bool>("game.awards.unlock", arguments =>
        {
            Assert.Equal(int.MaxValue, arguments.GetProperty("awardId").GetInt32());
            calls.Add("unlock");
            return true;
        });
        using var clear = _channel.Register<JsonElement, bool>("game.awards.clear", arguments =>
        {
            Assert.Equal(0, arguments.GetProperty("awardId").GetInt32());
            calls.Add("clear");
            return true;
        });

        IDisposable Track(string action)
        {
            return _channel.Register<object?, bool>("game.awards." + action, arguments =>
            {
                Assert.Null(arguments);
                calls.Add(action);
                return true;
            });
        }

        using var initialize = Track("initialize");
        using var register = Track("register");
        using var destroy = Track("destroy");
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var awards = new GameAwards(context);

        Assert.False(await awards.IsUltimateAwardEarnedAsync());
        Assert.Empty(calls);
        Assert.True(await awards.InitializeAwardSystemAsync());
        Assert.True(await awards.RegisterAwardSystemAsync());
        Assert.True(await awards.UnlockAwardAsync(int.MaxValue));
        Assert.True(await awards.ClearAwardAsync(0));
        Assert.True(await awards.DestroyAwardSystemAsync());
        Assert.Equal(["initialize", "register", "unlock", "clear", "destroy"], calls);
    }

    [Fact]
    public void GameAwardsRejectsNegativeIdsBeforeTransport()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new UnlockAward(-1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => _channel.Execute(new ClearAward(int.MinValue)));
    }
}
