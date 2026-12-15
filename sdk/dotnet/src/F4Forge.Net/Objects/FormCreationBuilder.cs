using System.Runtime.CompilerServices;

namespace F4Forge.Net.Objects;

/// <summary>An immutable creation request. Awaiting the same request again observes the same operation.</summary>
/// <typeparam name="TForm">The type of the source and created form.</typeparam>
public sealed class FormCreationBuilder<TForm> where TForm : Form, IFormType<TForm>
{
    private readonly Func<TForm?, Task<TForm>> _create;
    private readonly Lazy<Task<TForm>> _operation;

    internal FormCreationBuilder(Func<TForm?, Task<TForm>> create, TForm? source = null)
    {
        _create = create;
        _operation = new Lazy<Task<TForm>>(() => create(source));
    }

    /// <summary>Returns a new request that copies the source before applying explicit overrides.</summary>
    /// <param name="form">A source in the current plugin and game session.</param>
    /// <returns>A separate deferred request.</returns>
    public FormCreationBuilder<TForm> WithForm(TForm form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return new FormCreationBuilder<TForm>(_create, form);
    }

    /// <summary>Starts creation on the first await.</summary>
    /// <returns>The shared operation's awaiter.</returns>
    public TaskAwaiter<TForm> GetAwaiter() => _operation.Value.GetAwaiter();
}
