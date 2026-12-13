using F4Forge.Net.Objects;

namespace F4Forge.Net.Actors;

internal static class CombatArguments
{
    public static void ValidateDamage(Actor actor, Actor? attacker, float damage)
    {
        if (attacker is not null)
        {
            ProgressionArguments.RequireRelatedForm(actor, attacker, nameof(attacker));
        }
        if (!float.IsFinite(damage) || damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), "Damage must be finite and nonnegative.");
        }
    }
}
