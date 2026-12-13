using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Game.Time.Commands;

/// <summary>Requests a new global time multiplier and acknowledges the call.</summary>
/// <param name="Multiplier">Finite, nonnegative time multiplier.</param>
/// <param name="Immediate">Whether to apply the multiplier immediately.</param>
public sealed record SetGlobalTimeMultiplier(float Multiplier, bool Immediate) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "game.time.set_global_multiplier";

    /// <inheritdoc />
    public object Arguments => new { Multiplier, Immediate };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        if (!float.IsFinite(Multiplier) || Multiplier < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Multiplier));
        }
    }
}
