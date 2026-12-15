using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Logging.Commands;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Commands;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("FormCreation")]
public sealed class FormCreationTests
{
    [GameTest]
    [Covers(typeof(AddItem)), Covers(typeof(GetInventoryItemStacks))]
    public void MiscItemAppearsInInventory(GameTestContext test)
    {
        var item = Create<MiscItem>(test, "misc", "Token", new { Name = "Test token Ω", Weight = 0.25f, Value = 17 });
        CheckInventory(test, item, "Test token Ω", 0.25f, 17);
    }

    [GameTest]
    public void ClonePreservesOmittedFieldsAndOverridesZero(GameTestContext test)
    {
        var source = Create<MiscItem>(test, "misc", "Source", new { Name = "Original", Weight = 1.5f, Value = 22 });
        var copy = Create<MiscItem>(test, "misc", "Copy", new { Name = "Copy", Weight = 0f }, source);
        test.Assert.False(source.FormId == copy.FormId);
        CheckInventory(test, copy, "Copy", 0f, 22);
        CheckInventory(test, source, "Original", 1.5f, 22);
    }

    [GameTest]
    public void KeywordHasItsOwnIdentity(GameTestContext test)
    {
        var source = Create<Keyword>(test, "kywd", "Tag", new { });
        var copy = Create<Keyword>(test, "kywd", "TagCopy", new { }, source);
        test.Assert.False(source.FormId == copy.FormId);
        test.Assert.Equal("F4Forge.GameTests:TagCopy", copy.Snapshot.EditorId);
    }

    [GameTest]
    public void GlobalCanBeResolvedAfterCreation(GameTestContext test)
    {
        var source = Create<Global>(test, "glob", "Factor", new { Value = -1.5f });
        var copy = Create<Global>(test, "glob", "FactorCopy", new { Value = 0f }, source);
        test.Assert.False(source.FormId == copy.FormId);
        test.Assert.Equal("F4Forge.GameTests:FactorCopy", copy.Snapshot.EditorId);
    }

    [GameTest]
    [Covers(typeof(AddFormListEntry)), Covers(typeof(FormListContains))]
    public void ListCopiesHaveIndependentEntries(GameTestContext test)
    {
        var other = Create<MiscItem>(test, "misc", "SecondEntry", new { Name = "Another item" });
        var list = Create<FormList>(test, "flst", "List", new { });
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<Form>(VanillaForms.Stimpak)));
        Trace(test, "Adding the first list entry");
        test.Assert.True(test.Messages.Execute(new AddFormListEntry(list, item)));
        var copy = Create<FormList>(test, "flst", "ListCopy", new { }, list);
        Trace(test, "Checking copied entries");
        test.Assert.True(test.Messages.Query(new FormListContains(copy, item)));
        Trace(test, "Adding a separate entry to the copy");
        test.Assert.True(test.Messages.Execute(new AddFormListEntry(copy, other)));
        test.Assert.False(test.Messages.Query(new FormListContains(list, other)));
    }

    [GameTest]
    [Covers(typeof(GetConstructibleObject))]
    public void RecipeCopiesHaveIndependentRequirements(GameTestContext test)
    {
        var output = Create<MiscItem>(test, "misc", "RecipeOutput", new { Name = "Recipe output" });
        var bench = Create<Keyword>(test, "kywd", "RecipeBench", new { });
        var fields = new
        {
            CreatedItemId = output.FormId,
            BenchKeywordId = bench.FormId,
            Count = 2,
            WorkshopPriority = 7,
            RequiredItems = new[] { new { FormId = VanillaForms.Stimpak, Count = 3 } }
        };
        var recipe = Create<ConstructibleObject>(test, "cobj", "Recipe", fields, referenceSession: output.Session);
        var copy = Create<ConstructibleObject>(test, "cobj", "RecipeCopy",
            new { RequiredItems = Array.Empty<object>(), WorkshopPriority = 0 }, recipe);
        var original = test.Messages.Query(new GetConstructibleObject(recipe));
        var cloned = test.Messages.Query(new GetConstructibleObject(copy));
        test.Assert.Equal(output.FormId, cloned.CreatedItemId);
        test.Assert.Equal(bench.FormId, cloned.BenchKeywordId);
        test.Assert.Equal((ushort)2, cloned.Count);
        test.Assert.Equal((ushort)0, cloned.WorkshopPriority);
        test.Assert.Equal(0, cloned.RequiredItems.Count);
        test.Assert.Equal((ushort)7, original.WorkshopPriority);
        test.Assert.Equal(new RecipeIngredientSnapshot(VanillaForms.Stimpak, 3), original.RequiredItems.Single());
    }

    [GameTest]
    public void SameDeclarationIsIdempotentAndRejectsChanges(GameTestContext test)
    {
        var item = Create<MiscItem>(test, "misc", "Repeat", new { Name = "Stable" });
        var repeated = Create<MiscItem>(test, "misc", "Repeat", new { Name = "Stable" });
        test.Assert.Equal(item.FormId, repeated.FormId);
        test.Assert.Throws<MessageException>(() => Create<MiscItem>(test, "misc", "Repeat", new { Name = "Changed" }));
    }

    [GameTest]
    public void FailedDraftCanBeRetried(GameTestContext test)
    {
        test.Assert.Throws<MessageException>(() => Create<MiscItem>(test, "misc", "Retry", new { Weight = -1 }));
        var created = Create<MiscItem>(test, "misc", "Retry", new { Name = "Recovered" });
        test.Assert.Equal("Recovered", created.Snapshot.Name);
    }

    [GameTest]
    public void TemporaryDraftIsRejectedBeforeRegistration(GameTestContext test)
    {
        var error = test.Assert.Throws<MessageException>(() => test.Messages.Call<FormSnapshot>("forms.create_misc", new
        {
            PluginId = "F4Forge.GameTests",
            Id = "Temporary",
            Lifetime = "Temporary",
            Fields = new { Name = "Temporary" }
        }));
        test.Assert.True(error.Message.Contains("Invalid form lifetime.", StringComparison.Ordinal));
        Create<MiscItem>(test, "misc", "Temporary", new { Name = "Registered" });
    }

    [GameTest]
    public void PersistentItemResolvesByItsRegisteredId(GameTestContext test)
    {
        var fields = new { Name = "Registered item" };
        var item = Create<MiscItem>(test, "misc", "Persistent", fields, lifetime: FormLifetime.Persistent);
        var repeated = Create<MiscItem>(test, "misc", "Persistent", fields,
            lifetime: FormLifetime.Persistent, savedFormId: item.FormId);
        test.Assert.Equal(item.FormId, repeated.FormId);
    }

    internal static TForm Create<TForm>(GameTestContext test, string type, string id, object fields,
        TForm? source = null, FormLifetime lifetime = FormLifetime.Session, uint? savedFormId = null,
        ulong? referenceSession = null)
        where TForm : Form, IFormType<TForm>
    {
        // Exercise the native boundary directly, including requests that the managed builder rejects.
        var result = test.Messages.Call<FormSnapshot>("forms.create_" + type, new
        {
            PluginId = "F4Forge.GameTests",
            Id = id,
            Lifetime = lifetime.ToString(),
            SourceId = source?.FormId,
            SourceSession = source?.Session,
            SavedFormId = savedFormId,
            ReferenceSession = referenceSession,
            Fields = fields
        });
        var resolved = test.Assert.NotNull(test.Objects.Query(new FormById<TForm>(result.FormId)));
        test.Assert.Equal(result.Session, resolved.Session);
        var state = test.Messages.Query(new GetFormState(resolved));
        test.Assert.True(state.IsCreated);
        test.Assert.False(state.IsDeleted);
        Trace(test, $"Resolved {id} as {resolved.FormId:X8}");
        return resolved;
    }

    private static void Trace(GameTestContext test, string message)
    {
        test.Messages.Execute(new WriteLog("info", test.TestName, message));
    }

    private static void CheckInventory(GameTestContext test, MiscItem item, string name, float weight, int value)
    {
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        test.OnCleanup(() =>
        {
            Trace(test, $"Removing {item.FormId:X8}");
            test.Messages.Call<bool>("console.execute", new { Command = $"player.removeitem {item.FormId:X8} 2" });
        });
        Trace(test, $"Adding {item.FormId:X8}");
        test.Assert.True(test.Messages.Execute(new AddItem(player, item, 2)));
        Trace(test, $"Reading stacks for {item.FormId:X8}");
        var stack = test.Messages.Query(new GetInventoryItemStacks(player, item)).Single();
        Trace(test, $"Read {stack.DisplayName} x{stack.Count}, weight {stack.Weight}, value {stack.Value}");
        test.Assert.Equal(2u, stack.Count);
        test.Assert.Equal(name, stack.DisplayName);
        test.Assert.Equal(weight, stack.Weight);
        test.Assert.Equal(value, stack.Value);
    }
}
