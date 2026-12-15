using F4Forge.Net.Game.Events;
using F4Forge.Net.Logging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Events;
using F4Forge.Net.Plugins;
using F4Forge.Net.Saves.Events;

namespace LegendaryEnchantment;

internal sealed class LegendaryChipRegistration(PluginContext context)
{
    private readonly GameForms _forms = new(context);

    internal Task OnFormsRestoredAsync(FormsRestoredEvent notification, CancellationToken cancellationToken)
    {
        return RegisterChipAsync(cancellationToken);
    }

    internal async Task OnNewGameAsync(NewGameEvent notification, CancellationToken cancellationToken)
    {
        // A save load supersedes both the wait and any queued creation for the new game.
        using var newGame = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        using var loading = context.Subscribe<SaveLoadingEvent>(_ => newGame.Cancel());

        try
        {
            var world = new NewGameReadiness(context);
            await world.WaitAsync(newGame.Token);
            await RegisterChipAsync(newGame.Token);
        }
        catch (OperationCanceledException) when (newGame.IsCancellationRequested)
        {
            // The next save registers its own chip after restoration.
        }
    }

    private async Task RegisterChipAsync(CancellationToken cancellationToken)
    {
        var chip = await _forms.CreateAsync(LegendaryChip.Definition, cancellationToken);
        context.LogInfo($"Legendary Chip registered. Console command: player.additem {chip.FormId:X8} 1");
    }
}
