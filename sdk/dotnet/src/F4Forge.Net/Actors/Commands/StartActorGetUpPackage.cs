using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a get-up package for a seated or sleeping actor.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record StartActorGetUpPackage(Actor Actor)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.start_get_up_package";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
