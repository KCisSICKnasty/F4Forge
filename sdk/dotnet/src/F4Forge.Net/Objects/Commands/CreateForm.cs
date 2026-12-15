using F4Forge.Net.Messaging;
using F4Forge.Net.Objects.Definitions;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

// GameForms owns the save mapping. Keep the raw registration command inside that boundary.
internal sealed record CreateForm<TForm>(
    string PluginId,
    FormDefinition<TForm> Definition,
    TForm? Source,
    uint? SavedFormId) : ICommand<FormSnapshot> where TForm : Form, IFormType<TForm>
{
    public string MethodName => "forms.create_" + Definition.Signature.ToLowerInvariant();

    public object Arguments => new
    {
        PluginId,
        Definition.Id,
        Lifetime = Definition.Lifetime.ToString(),
        SourceId = Source?.FormId,
        SourceSession = Source?.Session,
        ReferenceSession = Definition.References.FirstOrDefault()?.Session,
        SavedFormId,
        Definition.Fields
    };

    public void Validate(IMessageChannel messages)
    {
        if (Source is not null && !ReferenceEquals(Source.Messages, messages))
        {
            throw new ArgumentException("The source belongs to a different plugin.", nameof(Source));
        }
        var session = Source?.Session;
        foreach (var reference in Definition.References)
        {
            session ??= reference.Session;
            if (!ReferenceEquals(reference.Messages, messages) || session != reference.Session)
            {
                throw new ArgumentException("All referenced forms must belong to the same plugin and session.", nameof(Definition));
            }
        }
    }
}
