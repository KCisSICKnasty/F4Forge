using F4Forge.Net.Game.Events;
using F4Forge.Net.Objects.Events;
using F4Forge.Net.Plugins;

namespace LegendaryEnchantment;

/// <summary>Entry point discovered by the F4Forge host.</summary>
public sealed class Plugin : IPlugin
{
    /// <inheritdoc />
    public Task StartAsync(PluginContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var registration = new LegendaryChipRegistration(context);
        context.Subscribe<FormsRestoredEvent>(registration.OnFormsRestoredAsync);
        context.Subscribe<NewGameEvent>(registration.OnNewGameAsync);

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
