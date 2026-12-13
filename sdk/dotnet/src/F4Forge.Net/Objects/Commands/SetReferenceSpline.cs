using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects.Commands;

/// <summary>Updates an existing bendable spline. Omitted optional values stay unchanged.</summary>
public sealed record SetReferenceSpline(
    Reference Reference,
    float Thickness,
    float Slack,
    Position? HalfExtents = null,
    bool? DetachedEnd = null) : FormOperation(Reference), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "forms.set_spline";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Form.FormId,
        Form.Session,
        Thickness,
        Slack,
        HalfExtents,
        DetachedEnd
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!ReferenceEquals(Form, Reference))
        {
            throw new ArgumentException("The reference must match the validated form.");
        }
        if (!float.IsFinite(Thickness) || Thickness < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Thickness));
        }
        if (!float.IsFinite(Slack))
        {
            throw new ArgumentOutOfRangeException(nameof(Slack));
        }
        if (HalfExtents is { } size &&
            (!float.IsFinite(size.X) || !float.IsFinite(size.Y) || !float.IsFinite(size.Z) ||
             size.X < 0 || size.Y < 0 || size.Z < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(HalfExtents));
        }
    }
}
