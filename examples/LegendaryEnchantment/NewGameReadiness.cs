using F4Forge.Net.Game.Events;
using F4Forge.Net.Game.State.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;
using F4Forge.Net.UI.Events;
using F4Forge.Net.UI.Queries;

namespace LegendaryEnchantment;

internal sealed class NewGameReadiness(PluginContext context)
{
    private readonly GameThread _gameThread = new(context);
    private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        // Subscribe before checking so a menu closing during the first check cannot be missed.
        using var data = context.Subscribe<GameDataReadyEvent>(OnGameDataReadyAsync);
        using var menus = context.Subscribe<MenuChangedEvent>(OnMenuChangedAsync);

        await CheckAsync(cancellationToken);
        await _ready.Task.WaitAsync(cancellationToken);
    }

    private Task OnGameDataReadyAsync(GameDataReadyEvent notification, CancellationToken cancellationToken)
    {
        return notification.Ready ? CheckAsync(cancellationToken) : Task.CompletedTask;
    }

    private async Task OnMenuChangedAsync(MenuChangedEvent menu, CancellationToken cancellationToken)
    {
        if (menu.Opening || menu.MenuName is not ("MainMenu" or "LoadingMenu"))
        {
            return;
        }

        // Query the menu stack after the engine has processed the close notification.
        await Task.Yield();
        await CheckAsync(cancellationToken);
    }

    private async Task CheckAsync(CancellationToken cancellationToken)
    {
        if (await _gameThread.RunAsync(IsWorldReady, cancellationToken))
        {
            _ready.TrySetResult();
        }
    }

    private bool IsWorldReady()
    {
        return context.Messages.Query(new IsGameDataLoaded())
            && !context.Messages.Query(new IsMenuOpen("MainMenu"))
            && !context.Messages.Query(new IsMenuOpen("LoadingMenu"));
    }
}
