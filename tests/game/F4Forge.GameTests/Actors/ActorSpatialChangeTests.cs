using System.Globalization;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorSpatialChanges")]
public sealed class ActorSpatialChangeTests
{
    [GameTest]
    [Covers(typeof(SetActorHeading)), CoversNative("RE::Actor::SetHeading")]
    [Covers(typeof(SetActorPosition)), CoversNative("RE::Actor::SetPosition")]
    public void PlayerPositionAndHeadingRoundTrip(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var original = test.Messages.Query(new GetReferenceSnapshot(player)).Position;
        var heading = test.Messages.Query(new GetActorHeading(player));
        test.OnCleanup(() => test.Messages.Execute(new SetActorHeading(player, heading)));
        test.OnCleanup(() => test.Messages.Execute(new SetActorPosition(player, original)));

        var destination = original with { X = original.X + 2 };
        test.Assert.True(test.Messages.Execute(new SetActorPosition(player, destination)));
        var actual = test.Messages.Query(new GetReferenceSnapshot(player)).Position;
        test.Assert.Near(destination.X, actual.X, 0.1f);
        var target = heading < 1 ? 1.25f : 0.75f;
        test.Assert.True(test.Messages.Execute(new SetActorHeading(player, target)));
        test.Assert.Near(target, test.Messages.Query(new GetActorHeading(player)));
    }

    [GameTest]
    [Covers(typeof(SetActorSneaking)), CoversNative("RE::Actor::SetSneaking")]
    [Covers(typeof(SetActorAlpha)), CoversNative("RE::Actor::SetAlpha")]
    public void PlayerSneakingAndOpacityAreRestored(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var sneaking = test.Messages.Query(new IsActorSneaking(player));
        var alpha = test.Messages.Query(new GetActorAlpha(player));
        test.OnCleanup(() => test.Messages.Execute(new SetActorSneaking(player, sneaking)));
        test.OnCleanup(() => test.Messages.Execute(new SetActorAlpha(player, alpha)));

        test.Messages.Execute(new SetActorSneaking(player, !sneaking));
        test.Assert.Equal(!sneaking, test.Messages.Query(new IsActorSneaking(player)));
        var target = alpha > 0.5f ? 0.25f : 0.75f;
        test.Assert.True(test.Messages.Execute(new SetActorAlpha(player, target)));
        test.Assert.Near(target, test.Messages.Query(new GetActorAlpha(player)));
    }

    [GameTest]
    [Covers(typeof(SetActorLastRiddenMount)), CoversNative("RE::Actor::SetLastRiddenMount")]
    public void PlayerCanClearTheLastMount(GameTestContext test)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        var previous = test.Objects.Query(new GetActorLastRiddenMount(player));
        test.OnCleanup(() => test.Messages.Execute(new SetActorLastRiddenMount(player, previous)));

        test.Assert.True(test.Messages.Execute(new SetActorLastRiddenMount(player, null)));
        test.Assert.Null(test.Objects.Query(new GetActorLastRiddenMount(player)));
    }

    [GameTest]
    [Covers(typeof(SetActorRefraction)), CoversNative("RE::Actor::SetRefraction")]
    [Covers(typeof(SetActorStartingPosition)), CoversNative("RE::Actor::SetActorStartingPosition")]
    public void DisposableActorAcceptsRefractionAndStartingPosition(GameTestContext test)
    {
        // These operations have no public getter for restoring the previous state.
        var configuredId = Environment.GetEnvironmentVariable("F4FORGE_TEST_DISPOSABLE_ACTOR");
        if (string.IsNullOrWhiteSpace(configuredId))
        {
            test.Skip("Provide a loaded disposable NPC reference in F4FORGE_TEST_DISPOSABLE_ACTOR.");
        }
        var id = uint.Parse(configuredId, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        test.Assert.True(id != VanillaForms.Player && id != 0);
        var actor = test.Assert.NotNull(test.Objects.Query(new FormById<Actor>(id)));
        test.OnCleanup(() => test.Messages.Execute(new SetActorRefraction(actor, false, 0)));

        test.Assert.True(test.Messages.Execute(new SetActorRefraction(actor, true, 0.25f)));
        test.Assert.True(test.Messages.Execute(new SetActorStartingPosition(actor)));
    }
}
