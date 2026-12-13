using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Refreshes the controller settings of an NPC in combat and returns its flags.</summary>
/// <param name="Actor">An active NPC with loaded 3D.</param>
public sealed record UpdateActorCombatControllerSettings(Actor Actor)
    : ActorOperation(Actor), ICommand<uint>
{
    /// <inheritdoc />
    public override string MethodName => "actors.update_combat_controller_settings";

    /// <inheritdoc />
    public override object Arguments => new { Actor.FormId, Actor.Session };
}
