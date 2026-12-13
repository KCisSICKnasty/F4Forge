using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Assigns an AI package after checking its provenance.</summary>
/// <param name="Actor">The acting character.</param>
/// <param name="Package">The package definition.</param>
/// <param name="Temporary">Whether to use the temporary package path.</param>
/// <param name="Created">True only for a runtime-created package.</param>
/// <param name="AllowFromFurniture">Whether the package may begin while using furniture.</param>
public sealed record AssignActorPackage(
    Actor Actor,
    ActorPackage Package,
    bool Temporary,
    bool Created,
    bool AllowFromFurniture)
    : ActorOperation(Actor), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.assign_package";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Actor.FormId,
        Actor.Session,
        PackageFormId = Package.FormId,
        PackageSession = Package.Session,
        Temporary,
        Created,
        AllowFromFurniture
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ProgressionArguments.RequireRelatedForm(Actor, Package, nameof(Package));
    }
}
