using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Sets local map visibility and reads back the resulting flag.</summary>
public sealed record SetFormOnLocalMap(Form Form, bool Visible) : FormOperation(Form), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.set_on_local_map";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session, Visible };
}
