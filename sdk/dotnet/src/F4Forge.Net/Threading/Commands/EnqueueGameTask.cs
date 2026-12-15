using F4Forge.Net.Operations;

namespace F4Forge.Net.Threading.Commands;

/// <summary>Schedules a tracked game-thread callback.</summary>
internal sealed record EnqueueGameTask(string TaskId) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "threading.enqueue";

    /// <inheritdoc />
    public object Arguments => new { TaskId };
}
