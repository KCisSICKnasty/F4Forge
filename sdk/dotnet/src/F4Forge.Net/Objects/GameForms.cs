using System.Buffers.Binary;
using System.Text;
using F4Forge.Net.Game.World;
using F4Forge.Net.Objects.Commands;
using F4Forge.Net.Objects.Definitions;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Saves;

namespace F4Forge.Net.Objects;

/// <summary>Declares engine forms in the owning plugin's scope.</summary>
public sealed class GameForms
{
    private readonly PluginContext _context;
    private readonly GameSaveData _save;
    private readonly GameWorld _world;

    /// <summary>Creates a facade for one plugin.</summary>
    /// <param name="context">The plugin that owns the declarations.</param>
    /// <param name="saveId">Optional stable namespace, defaulting to the plugin assembly name.</param>
    public GameForms(PluginContext context, string? saveId = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
        _save = new GameSaveData(context, saveId);
        _world = new GameWorld(context);
    }

    /// <summary>Prepares a declaration. Await directly or specify a source with WithForm first.
    /// Creation waits for world entry and form restoration. Re-declare persistent
    /// records after loading each save, before using them.</summary>
    /// <typeparam name="TForm">The form type inferred from the definition.</typeparam>
    /// <param name="definition">Identity, lifetime and overrides.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>A deferred, awaitable request.</returns>
    public FormCreationBuilder<TForm> CreateAsync<TForm>(
        FormDefinition<TForm> definition,
        CancellationToken cancellationToken = default) where TForm : Form, IFormType<TForm>
    {
        ArgumentNullException.ThrowIfNull(definition);
        return new FormCreationBuilder<TForm>(source => _world.RunWhenReadyAsync(
            () => Create(definition, source), cancellationToken));
    }

    private TForm Create<TForm>(FormDefinition<TForm> definition, TForm? source)
        where TForm : Form, IFormType<TForm>
    {
        definition.Validate();
        var key = "forms.v1." + definition.Id;
        var persistent = definition.Lifetime == FormLifetime.Persistent;
        var saved = persistent ? _save.Get(key) : null;
        uint? savedId = saved is null ? null : ReadIdentity(saved, definition.Signature);

        var command = new CreateForm<TForm>(_save.SaveId, definition, source, savedId);
        var snapshot = _context.Messages.Execute(command);
        if (snapshot is null || snapshot.Session == 0 || !IsCreatedFormId(snapshot.FormId)
            || (savedId.HasValue && savedId != snapshot.FormId))
        {
            throw new InvalidOperationException("Registration did not return the expected form identity.");
        }
        var result = new Form(_context.Messages, snapshot).As<TForm>();
        if (persistent && saved is null)
        {
            // The co-save format is independent of the host's wire serializer.
            var identity = new byte[8];
            Encoding.ASCII.GetBytes(definition.Signature, identity);
            BinaryPrimitives.WriteUInt32LittleEndian(identity.AsSpan(4), result.FormId);
            _save.Set(key, identity);
        }
        return result;
    }

    private static uint ReadIdentity(byte[] identity, string signature)
    {
        if (identity.Length != 8 || Encoding.ASCII.GetString(identity, 0, 4) != signature)
        {
            throw new InvalidDataException("The saved form identity is invalid or has a different record type.");
        }
        var id = BinaryPrimitives.ReadUInt32LittleEndian(identity.AsSpan(4));
        if (!IsCreatedFormId(id))
        {
            throw new InvalidDataException("The saved form ID is outside the range for runtime-created forms.");
        }
        return id;
    }

    private static bool IsCreatedFormId(uint id) => id is > 0xFF000000 and < uint.MaxValue;
}
