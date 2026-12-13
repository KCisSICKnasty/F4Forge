using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a do-nothing AI package.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record StartActorDoNothingPackage(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.start_do_nothing_package";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
