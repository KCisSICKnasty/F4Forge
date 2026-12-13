using System.Globalization;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Actors;

[GameTestSuite("ActorProgressionChanges")]
public sealed class ActorProgressionChangeTests
{
    [GameTest]
    [Covers(typeof(AddActorPerk)), CoversNative("RE::Actor::AddPerk")]
    [Covers(typeof(RemoveActorPerk)), CoversNative("RE::Actor::RemovePerk")]
    public void DisposableActorAddsAndRemovesATestPerk(GameTestContext test)
    {
        var actor = DisposableActor(test);
        var perk = FixtureForm<Perk>(test, "F4FORGE_TEST_PERK");
        var rank = new GetActorPerkRank(actor, perk);
        test.Assert.Equal((byte)0, test.Messages.Query(rank));
        test.OnCleanup(() =>
        {
            if (test.Messages.Query(rank) != 0)
            {
                test.Messages.Execute(new RemoveActorPerk(actor, perk));
            }
        });
        test.Messages.Execute(new AddActorPerk(actor, perk, 1));
        test.Assert.Equal((byte)1, test.Messages.Query(rank));
        test.Messages.Execute(new RemoveActorPerk(actor, perk));
        test.Assert.Equal((byte)0, test.Messages.Query(rank));
    }

    [GameTest]
    [Covers(typeof(ApplyActorPerksFromBase)), CoversNative("RE::Actor::ApplyPerksFromBase")]
    [Covers(typeof(CheckActorTemporaryModifiers)), CoversNative("RE::Actor::CheckTempModifiers")]
    public void DisposableActorReappliesBasePerksAndChecksModifiers(GameTestContext test)
    {
        var actor = DisposableActor(test);
        test.Assert.True(test.Messages.Execute(new ApplyActorPerksFromBase(actor)));
        test.Assert.True(test.Messages.Execute(new CheckActorTemporaryModifiers(actor)));
    }

    [GameTest]
    [Covers(typeof(RewardActorExperience)), CoversNative("RE::Actor::RewardExperience")]
    public void DisposableActorReceivesExperienceRequest(GameTestContext test)
    {
        var actor = DisposableActor(test);
        test.Assert.True(test.Messages.Execute(new RewardActorExperience(actor, 1, Direct: true)));
    }

    [GameTest]
    [Covers(typeof(UseActorSkill)), CoversNative("RE::Actor::UseSkill")]
    public void DisposableActorReceivesSkillUseRequest(GameTestContext test)
    {
        var actor = DisposableActor(test);
        var skill = FixtureForm<ActorValue>(test, "F4FORGE_TEST_SKILL");
        test.Assert.True(test.Messages.Execute(new UseActorSkill(actor, skill, 0.25f, actor)));
    }

    [GameTest]
    [Covers(typeof(ModifyActorSpecial))]
    public void SpecialChangeUpdatesTheBaseValue(GameTestContext test)
    {
        var actor = DisposableActor(test);
        var strength = test.Assert.NotNull(test.Objects.Query(new FormByEditorId<ActorValue>("Strength")));
        var query = new GetActorValue(actor, strength, ActorValueKind.Base);
        var original = test.Messages.Query(query);
        test.OnCleanup(() => test.Messages.Execute(new SetActorBaseValue(actor, strength, original)));
        var changed = test.Messages.Execute(new ModifyActorSpecial(actor, strength, 1));
        test.Assert.Near(original + 1, changed);
        test.Assert.Near(changed, test.Messages.Query(query));
    }

    private static Actor DisposableActor(GameTestContext test)
    {
        var actor = FixtureForm<Actor>(test, "F4FORGE_TEST_DISPOSABLE_ACTOR");
        test.Assert.True(actor.FormId != VanillaForms.Player);
        return actor;
    }

    private static T FixtureForm<T>(GameTestContext test, string variable) where T : Form, IFormType<T>
    {
        var configuredId = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(configuredId))
        {
            test.Skip($"Provide a disposable test form in {variable}.");
        }
        var id = uint.Parse(configuredId, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return test.Assert.NotNull(test.Objects.Query(new FormById<T>(id)));
    }
}
