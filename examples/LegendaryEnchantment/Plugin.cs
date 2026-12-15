using F4Forge.Net.Game.World.Events;
using F4Forge.Net.Logging;
using F4Forge.Net.Objects;
using F4Forge.Net.Plugins;

namespace LegendaryEnchantment;

/// <summary>Entry point discovered by the F4Forge host.</summary>
public sealed class Plugin : IPlugin
{
    /// <inheritdoc />
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var forms = new GameForms(context);
        context.Subscribe<WorldReadyEvent>(async (world, token) =>
        {
            if (!world.FirstEntry)
            {
                return;
            }

            var chip = await forms.CreateAsync(LegendaryChip.Definition, token);
            context.LogInfo($"Legendary Chip registered. Console command: player.additem {chip.FormId:X8} 1");
        });

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
