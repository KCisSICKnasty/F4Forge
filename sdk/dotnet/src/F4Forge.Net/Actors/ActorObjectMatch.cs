namespace F4Forge.Net.Actors;

/// <summary>Result of an actor's package object check.</summary>
/// <param name="Found">Whether the requested count was satisfied.</param>
/// <param name="MatchType">The match classification returned by the engine.</param>
public sealed record ActorObjectMatch(bool Found, PackageObjectType MatchType);
