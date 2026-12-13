using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Awards.Commands;

/// <summary>Requests an unlock that may affect the platform account. True acknowledges the call.</summary>
/// <param name="AwardId">A nonnegative identifier supported by the current awards provider.</param>
public sealed record UnlockAward(int AwardId) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.awards.unlock";

    /// <inheritdoc />
    public object Arguments => new { AwardId };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(AwardId);
    }
}
