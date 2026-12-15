using System.Text;

namespace F4Forge.Net.Objects.Definitions;

/// <summary>Common identity and lifetime of a plugin-defined record.</summary>
public abstract record FormDefinition
{
    /// <summary>Stable, case-sensitive identifier within the plugin.</summary>
    public required string Id { get; init; }

    /// <summary>Controls how the record is tracked across game sessions.</summary>
    public FormLifetime Lifetime { get; init; } = FormLifetime.Persistent;

    internal abstract string Signature { get; }

    internal virtual object Fields => new { };

    internal virtual IEnumerable<Form> References => [];

    internal virtual void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Id);
        ValidateText(Id, nameof(Id), 128);
        if (!Enum.IsDefined(Lifetime))
        {
            throw new ArgumentOutOfRangeException(nameof(Lifetime));
        }
    }

    private protected static void ValidateText(string? text, string parameter, int maxBytes)
    {
        if (text is not null && (text.Contains('\0') || Encoding.UTF8.GetByteCount(text) > maxBytes))
        {
            throw new ArgumentException($"Text must fit in {maxBytes} UTF-8 bytes without null characters.", parameter);
        }
    }
}

/// <summary>Associates a definition with its permitted source and result type.</summary>
/// <typeparam name="TForm">The scoped form wrapper returned after registration.</typeparam>
public abstract record FormDefinition<TForm> : FormDefinition where TForm : Form, IFormType<TForm>;
