using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Starts NPC dialogue with optional package locations and returns the engine result.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Target">The other actor in the same session.</param>
/// <param name="LocationPackage">A persistent package supplying the first location, or null for engine defaults.</param>
/// <param name="SecondaryLocationPackage">A persistent package supplying the second location, or null for engine defaults.</param>
public sealed record StartActorDialogue(
    Actor Actor,
    Actor Target,
    ActorPackage? LocationPackage = null,
    ActorPackage? SecondaryLocationPackage = null)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.start_dialogue";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        TargetFormId = Target.FormId,
        TargetSession = Target.Session,
        LocationPackageFormId = LocationPackage?.FormId,
        LocationPackageSession = LocationPackage?.Session,
        SecondaryLocationPackageFormId = SecondaryLocationPackage?.FormId,
        SecondaryLocationPackageSession = SecondaryLocationPackage?.Session
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Target, nameof(Target));
        if (Target.FormId == Actor.FormId)
        {
            throw new ArgumentException("Expected a different target.", nameof(Target));
        }
        if (LocationPackage is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, LocationPackage, nameof(LocationPackage));
        }
        if (SecondaryLocationPackage is not null)
        {
            ProgressionArguments.RequireRelatedForm(Actor, SecondaryLocationPackage, nameof(SecondaryLocationPackage));
        }
    }
}
