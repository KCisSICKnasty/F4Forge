using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Requests a flee package with explicit distances and optional destination.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="FleeFrom">The reference from which the actor flees.</param>
/// <param name="RunOnce">Whether to run the package once.</param>
/// <param name="Knows">The engine's knowledge flag.</param>
/// <param name="CombatMode">Whether to use combat mode.</param>
/// <param name="FromDistance">Finite nonnegative distance from the source in game units.</param>
/// <param name="ToDistance">Finite nonnegative distance to the destination in game units.</param>
/// <param name="DestinationCell">Optional destination cell.</param>
/// <param name="Destination">Optional destination reference in the selected cell.</param>
public sealed record StartActorFlee(
    Actor Actor,
    Reference FleeFrom,
    bool RunOnce,
    bool Knows,
    bool CombatMode,
    float FromDistance,
    float ToDistance,
    Cell? DestinationCell = null,
    Reference? Destination = null)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.start_flee";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        FleeFromFormId = FleeFrom.FormId,
        FleeFromSession = FleeFrom.Session,
        RunOnce,
        Knows,
        CombatMode,
        FromDistance,
        ToDistance,
        DestinationCellFormId = DestinationCell?.FormId,
        DestinationCellSession = DestinationCell?.Session,
        DestinationFormId = Destination?.FormId,
        DestinationSession = Destination?.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, FleeFrom, nameof(FleeFrom));
        if (FleeFrom.FormId == Actor.FormId)
        {
            throw new ArgumentException("Expected a different target.", nameof(FleeFrom));
        }
        if (!float.IsFinite(FromDistance) || FromDistance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(FromDistance));
        }
        if (!float.IsFinite(ToDistance) || ToDistance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ToDistance));
        }
        if (DestinationCell is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, DestinationCell, nameof(DestinationCell));
        }
        if (Destination is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, Destination, nameof(Destination));
        }
    }
}
