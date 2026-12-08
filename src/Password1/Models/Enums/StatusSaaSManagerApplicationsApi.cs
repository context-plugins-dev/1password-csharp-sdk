using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The account's status on the application
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSaaSManagerApplicationsApi>))]
public sealed class StatusSaaSManagerApplicationsApi : OpenStringEnum<StatusSaaSManagerApplicationsApi>
{
    private StatusSaaSManagerApplicationsApi(string value) : base(value)
    {
    }

    public static readonly StatusSaaSManagerApplicationsApi Active = new("Active");

    public static readonly StatusSaaSManagerApplicationsApi Inactive = new("Inactive");

    public static readonly StatusSaaSManagerApplicationsApi NotProvisioned = new("NotProvisioned");

    public static readonly StatusSaaSManagerApplicationsApi Suspended = new("Suspended");

    public static readonly StatusSaaSManagerApplicationsApi Deleted = new("Deleted");

    public static readonly StatusSaaSManagerApplicationsApi Unknown = new("Unknown");

    public static readonly StatusSaaSManagerApplicationsApi WaitingToProvision = new("WaitingToProvision");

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
