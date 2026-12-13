using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Queries;

/// <summary>Returns the faction that tracks the actor's crimes, if any.</summary>
/// <param name="Actor">The acting character.</param>
public sealed record GetActorCrimeTrackingFaction(Actor Actor)
    : ActorQuery<FormSnapshot?>(Actor), IFormQuery<Faction>
{
    /// <inheritdoc />
    public override string MethodName => "actors.get_crime_tracking_faction";
}
