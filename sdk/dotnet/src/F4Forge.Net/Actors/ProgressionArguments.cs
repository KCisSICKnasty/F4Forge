using F4Forge.Net.Objects;

namespace F4Forge.Net.Actors;

internal static class ProgressionArguments
{
    public static void RequireRelatedForm(Actor actor, Form form, string name)
    {
        ArgumentNullException.ThrowIfNull(form, name);
        if (actor.Session != form.Session || !ReferenceEquals(actor.Messages, form.Messages))
        {
            throw new ArgumentException("The form must share the actor's plugin scope and session.", name);
        }
    }

    public static void RequireEntryPoint(PerkEntryPoint entryPoint)
    {
        if (!Enum.IsDefined(entryPoint))
        {
            throw new ArgumentOutOfRangeException(nameof(entryPoint));
        }
    }

    public static void RequireFinite(float value, string name)
    {
        if (!float.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(name, "The value must be finite.");
        }
    }
}
