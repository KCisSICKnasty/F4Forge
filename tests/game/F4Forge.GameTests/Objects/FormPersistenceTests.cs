using System.Buffers.Binary;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Commands;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Net.Saves.Events;
using F4Forge.Testing;
using static F4Forge.GameTests.Objects.FormCreationTests;

namespace F4Forge.GameTests.Objects;

[GameTestSuite("FormPersistence")]
public sealed class FormPersistenceTests
{
    private const string PluginId = "F4Forge.GameTests";
    private const string Key = "persistence-test.ids";

    // Explicit opt-in prevents a normal test run from creating a save in the player's profile.
    private static string SaveName(GameTestContext test)
    {
        var name = Environment.GetEnvironmentVariable("F4FORGE_FORMS_TEST_SAVE");
        if (name is null || !name.StartsWith("F4ForgeForms_", StringComparison.Ordinal) ||
            name.Length is < 22 or > 40 || !name[13..].All(char.IsAsciiDigit))
        {
            test.Skip("Set F4FORGE_FORMS_TEST_SAVE to a unique F4ForgeForms_<timestamp> for a disposable save.");
        }
        return name;
    }

    [GameTest(TimeoutSeconds = 25)]
    public async Task WriteDisposableSave(GameTestContext test)
    {
        var name = SaveName(test);
        await test.Game(() =>
        {
            var source = Create<MiscItem>(test, "misc", "SaveSource", new { Name = "Source", Value = 37 },
                lifetime: FormLifetime.Persistent);
            var item = Create<MiscItem>(test, "misc", "SaveItem", new { Name = "Saved token" },
                source, FormLifetime.Persistent);
            var bench = Create<Keyword>(test, "kywd", "SaveBench", new { }, lifetime: FormLifetime.Persistent);
            var recipe = Create<ConstructibleObject>(test, "cobj", "SaveRecipe", new
            {
                CreatedItemId = item.FormId,
                BenchKeywordId = bench.FormId,
                RequiredItems = new[] { new { FormId = source.FormId, Count = 2 } }
            }, lifetime: FormLifetime.Persistent, referenceSession: item.Session);
            var list = Create<FormList>(test, "flst", "SaveList", new { }, lifetime: FormLifetime.Persistent);
            test.Assert.True(test.Messages.Execute(new AddFormListEntry(list, item)));
            var ids = new byte[20];
            BinaryPrimitives.WriteUInt32LittleEndian(ids, item.FormId);
            BinaryPrimitives.WriteUInt32LittleEndian(ids.AsSpan(4), source.FormId);
            BinaryPrimitives.WriteUInt32LittleEndian(ids.AsSpan(8), bench.FormId);
            BinaryPrimitives.WriteUInt32LittleEndian(ids.AsSpan(12), recipe.FormId);
            BinaryPrimitives.WriteUInt32LittleEndian(ids.AsSpan(16), list.FormId);
            test.Assert.True(test.Messages.Call<bool>("saves.set_data", new { PluginId, Key, Data = ids }));
            var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
            test.Assert.True(test.Messages.Execute(new AddItem(player, item, 4)));
            test.Assert.Equal(4u, test.Messages.Query(new GetItemCount(player, item)));
        });
        var saved = test.ExpectEvent<SaveSavedEvent>(data =>
            data.SaveName?.Contains(name, StringComparison.OrdinalIgnoreCase) == true);
        await test.RunConsoleAsync($"save {name}");
        await saved;
    }

    [GameTest]
    public void ReadDisposableSave(GameTestContext test)
    {
        SaveName(test);
        // Resolve and inspect every saved form before requesting any declaration again.
        var ids = test.Assert.NotNull(test.Messages.Call<byte[]?>("saves.get_data", new { PluginId, Key }));
        test.Assert.Equal(20, ids.Length);
        var itemId = BinaryPrimitives.ReadUInt32LittleEndian(ids);
        var sourceId = BinaryPrimitives.ReadUInt32LittleEndian(ids.AsSpan(4));
        var benchId = BinaryPrimitives.ReadUInt32LittleEndian(ids.AsSpan(8));
        var recipeId = BinaryPrimitives.ReadUInt32LittleEndian(ids.AsSpan(12));
        var listId = BinaryPrimitives.ReadUInt32LittleEndian(ids.AsSpan(16));
        var item = test.Assert.NotNull(test.Objects.Query(new FormById<MiscItem>(itemId)));
        test.Assert.Equal("Saved token", item.Snapshot.Name);
        var player = test.Assert.NotNull(test.Objects.Query(new GetPlayer()));
        test.Assert.Equal(4u, test.Messages.Query(new GetItemCount(player, item)));
        var stack = test.Messages.Query(new GetInventoryItemStacks(player, item)).Single();
        test.Assert.Equal(37, stack.Value);
        var recipe = test.Assert.NotNull(test.Objects.Query(new FormById<ConstructibleObject>(recipeId)));
        var snapshot = test.Messages.Query(new GetConstructibleObject(recipe));
        test.Assert.Equal(itemId, snapshot.CreatedItemId);
        test.Assert.Equal(benchId, snapshot.BenchKeywordId);
        test.Assert.Equal(new RecipeIngredientSnapshot(sourceId, 2), snapshot.RequiredItems.Single());
        var list = test.Assert.NotNull(test.Objects.Query(new FormById<FormList>(listId)));
        test.Assert.True(test.Messages.Query(new FormListContains(list, item)));
        // The engine can restore FLST itself. The framework must recognize the
        // original declaration too, without allocating another list.
        var repeated = Create<FormList>(test, "flst", "SaveList", new { },
            lifetime: FormLifetime.Persistent, savedFormId: listId);
        test.Assert.Equal(listId, repeated.FormId);
        test.Assert.True(test.Messages.Query(new FormListContains(repeated, item)));
        test.Assert.Equal(4u, test.Messages.Query(new GetItemCount(player, item)));
    }
}
