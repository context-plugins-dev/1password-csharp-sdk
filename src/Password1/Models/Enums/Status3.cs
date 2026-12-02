using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The application's status, e.g. New, InReview, Managed, Accepted, Ignored, PlanToClose, Closed
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status3>))]
public sealed record Status3 : OpenStringEnum<Status3>
{
    private Status3(string value) : base(value)
    {
    }

    public static readonly Status3 New = new("New");

    public static readonly Status3 InReview = new("InReview");

    public static readonly Status3 Managed = new("Managed");

    public static readonly Status3 Accepted = new("Accepted");

    public static readonly Status3 Ignored = new("Ignored");

    public static readonly Status3 PlanToClose = new("PlanToClose");

    public static readonly Status3 Closed = new("Closed");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onInReview,
        Func<TResult> onManaged,
        Func<TResult> onAccepted,
        Func<TResult> onIgnored,
        Func<TResult> onPlanToClose,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == InReview => onInReview(),
            _ when this == Managed => onManaged(),
            _ when this == Accepted => onAccepted(),
            _ when this == Ignored => onIgnored(),
            _ when this == PlanToClose => onPlanToClose(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onInReview,
        Action onManaged,
        Action onAccepted,
        Action onIgnored,
        Action onPlanToClose,
        Action onClosed,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == InReview) onInReview();
        else if (this == Managed) onManaged();
        else if (this == Accepted) onAccepted();
        else if (this == Ignored) onIgnored();
        else if (this == PlanToClose) onPlanToClose();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
