using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The account's status on the application
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAppAccount>))]
public sealed class StatusAppAccount : OpenStringEnum<StatusAppAccount>
{
    private StatusAppAccount(string value) : base(value)
    {
    }

    public static readonly StatusAppAccount Active = new("Active");

    public static readonly StatusAppAccount Inactive = new("Inactive");

    public static readonly StatusAppAccount NotProvisioned = new("NotProvisioned");

    public static readonly StatusAppAccount Suspended = new("Suspended");

    public static readonly StatusAppAccount Deleted = new("Deleted");

    public static readonly StatusAppAccount Unknown = new("Unknown");

    public static readonly StatusAppAccount WaitingToProvision = new("WaitingToProvision");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onNotProvisioned,
        Func<TResult> onSuspended,
        Func<TResult> onDeleted,
        Func<TResult> onUnknown,
        Func<TResult> onWaitingToProvision,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == NotProvisioned => onNotProvisioned(),
            _ when this == Suspended => onSuspended(),
            _ when this == Deleted => onDeleted(),
            _ when this == Unknown => onUnknown(),
            _ when this == WaitingToProvision => onWaitingToProvision(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onInactive,
        Action onNotProvisioned,
        Action onSuspended,
        Action onDeleted,
        Action onUnknown,
        Action onWaitingToProvision,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == NotProvisioned) onNotProvisioned();
        else if (this == Suspended) onSuspended();
        else if (this == Deleted) onDeleted();
        else if (this == Unknown) onUnknown();
        else if (this == WaitingToProvision) onWaitingToProvision();
        else otherwise(Value);
    }
}
