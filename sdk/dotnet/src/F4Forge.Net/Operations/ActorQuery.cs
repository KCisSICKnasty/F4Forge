using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Reads a property of a single actor in the calling plugin's scope.</summary>
/// <param name="Actor">The resolved actor to query.</param>
/// <typeparam name="TResult">The copied result of the query.</typeparam>
public abstract record ActorQuery<TResult>(Actor Actor) : FormOperation(Actor), IQuery<TResult>
{
    /// <inheritdoc />
    public sealed override object Arguments => new { Actor.FormId, Actor.Session };

    /// <inheritdoc />
    public sealed override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy can change either positional property independently.
        if (!ReferenceEquals(Actor, Form))
        {
            throw new ArgumentException("The actor must match the query's form identity.", nameof(Actor));
        }
    }
}
