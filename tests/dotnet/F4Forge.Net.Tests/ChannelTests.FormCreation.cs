using System.Text.Json;
using F4Forge.Net.Game.World;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Definitions;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    private PluginContext FormsContext(string plugin = "FormsDemo.dll")
    {
        return new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer, plugin);
    }

    private static FormSnapshot CreatedFormSnapshot(string signature, uint id = 0xFF000042)
    {
        return new FormSnapshot(id, 7, signature, "Chip Ω", "", false, false, false);
    }

    [Fact]
    public async Task CreationIsDeferredTypedAndRunsOncePerRequest()
    {
        var context = FormsContext();
        var forms = new GameForms(context);
        var calls = 0;
        JsonElement request = default;
        using var world = RegisterReadyWorld();
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var create = _channel.Register<JsonElement, FormSnapshot>("forms.create_misc", args =>
        {
            ++calls;
            request = args.Clone();
            return CreatedFormSnapshot("MISC");
        });
        var source = new Form(context.Messages, CreatedFormSnapshot("MISC", 123)).As<MiscItem>();
        var pending = forms.CreateAsync(new MiscItemDefinition
        {
            Id = "Chip",
            Name = "Chip Ω",
            Weight = 0,
            Lifetime = FormLifetime.Session
        }).WithForm(source);

        Assert.Equal(0, calls);
        MiscItem created = await pending;
        Assert.Same(created, await pending);
        Assert.Equal(1, calls);
        Assert.Same(context.Messages, created.Messages);
        Assert.Equal(0xFF000042u, created.FormId);
        Assert.Equal("FormsDemo", request.GetProperty("pluginId").GetString());
        Assert.Equal(123u, request.GetProperty("sourceId").GetUInt32());
        Assert.Equal(7ul, request.GetProperty("sourceSession").GetUInt64());
        var fields = request.GetProperty("fields");
        Assert.Equal("Chip Ω", fields.GetProperty("name").GetString());
        Assert.Equal(0f, fields.GetProperty("weight").GetSingle());
        Assert.True(!fields.TryGetProperty("value", out var value) || value.ValueKind == JsonValueKind.Null);
    }

    [Fact]
    public async Task CreationWithoutSourceSupportsEachDefinition()
    {
        using var world = RegisterReadyWorld();
        var forms = new GameForms(FormsContext());
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var keyword = _channel.Register<JsonElement, FormSnapshot>("forms.create_kywd", args =>
        {
            Assert.Equal("Session", args.GetProperty("lifetime").GetString());
            Assert.True(!args.TryGetProperty("sourceId", out var id) || id.ValueKind == JsonValueKind.Null);
            return CreatedFormSnapshot("KYWD");
        });
        using var list = _channel.Register<JsonElement, FormSnapshot>("forms.create_flst", _ => CreatedFormSnapshot("FLST"));
        using var global = _channel.Register<JsonElement, FormSnapshot>("forms.create_glob", args =>
        {
            Assert.Equal(-1.5f, args.GetProperty("fields").GetProperty("value").GetSingle());
            return CreatedFormSnapshot("GLOB");
        });

        Keyword tag = await forms.CreateAsync(new KeywordDefinition { Id = "Tag", Lifetime = FormLifetime.Session });
        FormList entries = await forms.CreateAsync(new FormListDefinition { Id = "List", Lifetime = FormLifetime.Session });
        Global factor = await forms.CreateAsync(new GlobalDefinition
        {
            Id = "Factor",
            Value = -1.5f,
            Lifetime = FormLifetime.Session
        });
        Assert.Equal("KYWD", tag.Snapshot.Type);
        Assert.Equal("FLST", entries.Snapshot.Type);
        Assert.Equal("GLOB", factor.Snapshot.Type);
    }

    [Fact]
    public async Task PersistentDeclarationReusesSavedIdentityAndRejectsInvalidData()
    {
        using var world = RegisterReadyWorld();
        var forms = new GameForms(FormsContext());
        byte[]? saved = null;
        var calls = 0;
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var read = _channel.Register<JsonElement, byte[]?>("saves.get_data", args =>
        {
            Assert.Equal("forms.v1.Chip", args.GetProperty("key").GetString());
            return saved;
        });
        using var write = _channel.Register<JsonElement, bool>("saves.set_data", args =>
        {
            saved = args.GetProperty("data").GetBytesFromBase64();
            return true;
        });
        using var create = _channel.Register<JsonElement, FormSnapshot>("forms.create_misc", args =>
        {
            if (++calls == 2)
            {
                Assert.Equal(0xFF000042u, args.GetProperty("savedFormId").GetUInt32());
            }
            return CreatedFormSnapshot("MISC");
        });
        var item = new MiscItemDefinition { Id = "Chip" };
        var first = await forms.CreateAsync(item);
        Assert.NotNull(saved);
        var reloaded = await new GameForms(FormsContext()).CreateAsync(item);
        Assert.Equal(first.FormId, reloaded.FormId);
        await Assert.ThrowsAsync<InvalidDataException>(async () => await forms.CreateAsync(new KeywordDefinition { Id = "Chip" }));
        saved = [1, 2];
        await Assert.ThrowsAsync<InvalidDataException>(async () => await forms.CreateAsync(item));
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task RecipesSendScopedIdsAndRejectMixedSessionsAndInvalidIngredients()
    {
        using var world = RegisterReadyWorld();
        var context = FormsContext();
        var forms = new GameForms(context);
        var calls = 0;
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        using var create = _channel.Register<JsonElement, FormSnapshot>("forms.create_cobj", args =>
        {
            ++calls;
            Assert.Equal(7ul, args.GetProperty("referenceSession").GetUInt64());
            var fields = args.GetProperty("fields");
            Assert.Equal(11u, fields.GetProperty("createdItemId").GetUInt32());
            Assert.Equal(12u, fields.GetProperty("benchKeywordId").GetUInt32());
            Assert.Equal(2, fields.GetProperty("count").GetInt32());
            Assert.Equal(3, fields.GetProperty("requiredItems")[0].GetProperty("count").GetInt32());
            return CreatedFormSnapshot("COBJ");
        });
        var input = new Form(context.Messages, CreatedFormSnapshot("MISC", 13));
        var recipe = new ConstructibleObjectDefinition
        {
            Id = "Recipe",
            Lifetime = FormLifetime.Session,
            CreatedItem = new Form(context.Messages, CreatedFormSnapshot("MISC", 11)),
            BenchKeyword = new Form(context.Messages, CreatedFormSnapshot("KYWD", 12)).As<Keyword>(),
            Count = 2,
            RequiredItems = [new RecipeIngredient(input, 3)]
        };
        var result = await forms.CreateAsync(recipe);
        Assert.Equal("COBJ", result.Snapshot.Type);
        var stale = new Form(context.Messages, CreatedFormSnapshot("MISC", 13) with { Session = 9 });
        var foreign = new Form(FormsContext("Other.dll").Messages, CreatedFormSnapshot("MISC", 13));
        foreach (var item in new[] { stale, foreign })
        {
            await Assert.ThrowsAsync<ArgumentException>(async () =>
                await forms.CreateAsync(recipe with { RequiredItems = [new RecipeIngredient(item, 1)] }));
        }
        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await forms.CreateAsync(recipe with { RequiredItems = [new RecipeIngredient(input, 0)] }));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            await forms.CreateAsync(recipe with { Count = 0 }));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task InvalidAndCancelledRequestsNeverReachRegistration()
    {
        using var world = RegisterReadyWorld();
        var forms = new GameForms(FormsContext());
        using var thread = _channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        var definition = new MiscItemDefinition { Id = "Chip", Lifetime = FormLifetime.Session };
        var foreign = new Form(FormsContext("Other.dll").Messages, CreatedFormSnapshot("MISC")).As<MiscItem>();
        await Assert.ThrowsAsync<ArgumentException>(async () => await forms.CreateAsync(definition).WithForm(foreign));
        await Assert.ThrowsAsync<ArgumentException>(async () => await forms.CreateAsync(definition with { Id = " " }));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            await forms.CreateAsync(definition with { Weight = float.NaN }));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            await forms.CreateAsync(definition with { Value = -1 }));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            await forms.CreateAsync(definition, new CancellationToken(true)));
    }

    private IDisposable RegisterReadyWorld()
    {
        return _channel.Register<object?, WorldReadiness>("game.world.get_readiness", _ => new WorldReadiness(1, true));
    }
}
