using System.Text.Json;
using F4Forge.Net.Game.Time;
using F4Forge.Net.Game.Time.Commands;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public async Task GameTimeDispatchesEachReadAndPreservesTheMultiplierMode()
    {
        var checks = 0;
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ =>
        {
            checks++;
            return true;
        });
        using var ai = _channel.Register<object?, float>("game.time.get_ai_timer", _ => 3.5f);
        using var current = _channel.Register<object?, float>("game.time.get_global_multiplier", _ => 1f);
        using var target = _channel.Register<object?, float>("game.time.get_global_multiplier_target", _ => 0.5f);
        using var hours = _channel.Register<object?, float>("game.time.get_hours_passed", _ => 24.25f);
        using var month = _channel.Register<object?, uint>("game.time.get_month", _ => 0);
        using var set = _channel.Register<JsonElement, bool>("game.time.set_global_multiplier", arguments =>
        {
            Assert.Equal(0.25f, arguments.GetProperty("multiplier").GetSingle());
            Assert.False(arguments.GetProperty("immediate").GetBoolean());
            return true;
        });
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var time = new GameTime(context);

        Assert.Equal(3.5f, await time.GetAiTimerAsync());
        Assert.Equal(1f, await time.GetGlobalTimeMultiplierAsync());
        Assert.Equal(0.5f, await time.GetGlobalTimeMultiplierTargetAsync());
        Assert.Equal(24.25f, await time.GetHoursPassedAsync());
        Assert.Equal(0u, await time.GetMonthAsync());
        Assert.True(await time.SetGlobalTimeMultiplierAsync(0.25f, immediate: false));
        Assert.Equal(6, checks);
    }

    [Theory]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.NegativeInfinity)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidTimeMultipliersFailBeforeTransport(float multiplier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _channel.Execute(new SetGlobalTimeMultiplier(multiplier, true)));
    }
}
