using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The current status of the partner billing account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed record Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Entitled = new("entitled");

    public static readonly Status Provisioned = new("provisioned");

    public static readonly Status Activated = new("activated");

    public static readonly Status Suspended = new("suspended");

    public static readonly Status Deprovisioned = new("deprovisioned");

    public TResult Match<TResult>(Func<TResult> onEntitled,
        Func<TResult> onProvisioned,
        Func<TResult> onActivated,
        Func<TResult> onSuspended,
        Func<TResult> onDeprovisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Entitled => onEntitled(),
            _ when this == Provisioned => onProvisioned(),
            _ when this == Activated => onActivated(),
            _ when this == Suspended => onSuspended(),
            _ when this == Deprovisioned => onDeprovisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onEntitled,
        Action onProvisioned,
        Action onActivated,
        Action onSuspended,
        Action onDeprovisioned,
        Action<string> otherwise)
    {
        if (this == Entitled) onEntitled();
        else if (this == Provisioned) onProvisioned();
        else if (this == Activated) onActivated();
        else if (this == Suspended) onSuspended();
        else if (this == Deprovisioned) onDeprovisioned();
        else otherwise(Value);
    }
}
