namespace F4Forge.Net.Actors;

/// <summary>Last movement decisions recorded by the high AI process.</summary>
/// <param name="AllowRotation">Whether the graph allowed rotation.</param>
/// <param name="GraphDriven">Whether the graph drove movement.</param>
public readonly record struct ActorMotionState(bool AllowRotation, bool GraphDriven);
