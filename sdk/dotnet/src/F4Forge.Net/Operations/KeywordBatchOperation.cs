using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Captures a stable set of direct keyword edits on one record.</summary>
public abstract record KeywordBatchOperation : FormOperation
{
    private readonly Keyword[] _keywords;

    /// <summary>Copies the input before validation and dispatch.</summary>
    protected KeywordBatchOperation(Form form, IReadOnlyList<Keyword> keywords) : base(form)
    {
        ArgumentNullException.ThrowIfNull(keywords);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(keywords.Count, 256);
        _keywords = keywords.ToArray();
    }

    /// <inheritdoc />
    public sealed override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        KeywordIds = _keywords.Select(keyword => keyword.FormId).ToArray()
    };

    /// <inheritdoc />
    public sealed override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (Form.Snapshot.IsReference || Form.Session == 0)
        {
            throw new ArgumentException("Select a resolved base record for direct keyword edits.");
        }
        var ids = new HashSet<uint>();
        foreach (var keyword in _keywords)
        {
            ArgumentNullException.ThrowIfNull(keyword);
            if (keyword.Session != Form.Session || !ReferenceEquals(keyword.Messages, messages)
                || keyword.FormId == 0 || !ids.Add(keyword.FormId))
            {
                throw new ArgumentException("Keywords must be distinct and belong to the same plugin and session.");
            }
        }
    }
}
