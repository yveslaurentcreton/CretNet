using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>
/// Shared plumbing for Cn inputs: uniform Value binding plus optional
/// EditForm integration. Pass <c>For</c> inside an EditForm and the control
/// shows its validation state inline (red border + message under the field),
/// like the FluentValidation setup on the other screens.
/// </summary>
public abstract class CnInputBase<TValue> : ComponentBase, IDisposable
{
    [CascadingParameter] protected EditContext? EditContext { get; set; }

    /// <summary>What the field holds, for <c>@bind-Value</c>. Null is an
    /// empty field, which is not the same as zero. A text that a person
    /// cleared is an empty string.</summary>
    [Parameter] public TValue? Value { get; set; }

    /// <summary>Raised with the new value. A text reports every letter, a
    /// number when the field is left or Enter is pressed, a date or time as
    /// soon as it is complete, with null until then.</summary>
    [Parameter] public EventCallback<TValue?> ValueChanged { get; set; }

    /// <summary>The model property behind the field, such as
    /// <c>() =&gt; order.Amount</c>. Inside an EditForm the field then gets a
    /// red border and shows the messages of that property below it.</summary>
    [Parameter] public Expression<Func<TValue?>>? For { get; set; }

    /// <summary>The text above the field, which is also its accessible name.
    /// Empty leaves it out.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Shows the value without letting a person change it: a calendar,
    /// clock or list does not open and there is no clear button. Text can still
    /// be selected and copied.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Turns the field off: it cannot be clicked into and Tab skips it.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>No border until the pointer is over the field or the field is
    /// in use, for the cells of a list.</summary>
    [Parameter] public bool Subtle { get; set; }

    /// <summary>An extra CSS class on the outer element, around the label and the
    /// input.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>An inline style on the outer element, such as <c>width:240px</c>.
    /// Without a width the field fills the room it gets.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Any other attribute, such as <c>maxlength</c> or <c>data-*</c>.
    /// It goes on the input itself and wins from the field's own.
    /// <c>CnTimeField</c> does not pass it on.</summary>
    [Parameter(CaptureUnmatchedValues = true)] public Dictionary<string, object>? AdditionalAttributes { get; set; }

    private FieldIdentifier _field;
    private EditContext? _subscribedTo;

    protected IReadOnlyList<string> ValidationMessages =>
        EditContext is not null && For is not null ? EditContext.GetValidationMessages(_field).ToList() : [];

    protected string? InvalidClass => ValidationMessages.Count > 0 ? "cn-input--invalid" : null;

    protected string? SubtleClass => Subtle ? "cn-input--subtle" : null;

    protected override void OnParametersSet()
    {
        if (For is not null)
            _field = CreateField(For);

        if (!ReferenceEquals(_subscribedTo, EditContext))
        {
            if (_subscribedTo is not null)
                _subscribedTo.OnValidationStateChanged -= OnValidationStateChanged;

            _subscribedTo = EditContext;

            if (_subscribedTo is not null)
                _subscribedTo.OnValidationStateChanged += OnValidationStateChanged;
        }
    }

    // FieldIdentifier.Create rejects UnaryExpressions, so binding a
    // non-nullable property (DateTime/Guid) to a nullable input crashed the
    // whole render tree (owner-hit on the payment dialog): the compiler
    // silently wraps such accessors in Convert(...). Unwrap conversions and
    // build the identifier from the inner member access instead.
    private static FieldIdentifier CreateField(Expression<Func<TValue?>> accessor)
    {
        var body = accessor.Body;
        while (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
            body = unary.Operand;

        try
        {
            if (body is MemberExpression { Expression: not null } member)
            {
                var model = Expression.Lambda(member.Expression).Compile().DynamicInvoke();
                if (model is not null)
                    return new FieldIdentifier(model, member.Member.Name);
            }

            return FieldIdentifier.Create(accessor);
        }
        catch (ArgumentException)
        {
            // An exotic accessor should degrade to "no inline validation",
            // never take the page down.
            return new FieldIdentifier(accessor, string.Empty);
        }
    }

    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs e) => StateHasChanged();

    protected async Task SetValueAsync(TValue? value)
    {
        Value = value;
        await ValueChanged.InvokeAsync(value);

        if (EditContext is not null && For is not null)
            EditContext.NotifyFieldChanged(_field);
    }

    public void Dispose()
    {
        if (_subscribedTo is not null)
            _subscribedTo.OnValidationStateChanged -= OnValidationStateChanged;
    }
}
