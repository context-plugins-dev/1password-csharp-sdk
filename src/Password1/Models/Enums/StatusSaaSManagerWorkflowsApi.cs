using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The run's status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSaaSManagerWorkflowsApi>))]
public sealed record StatusSaaSManagerWorkflowsApi : OpenStringEnum<StatusSaaSManagerWorkflowsApi>
{
    private StatusSaaSManagerWorkflowsApi(string value) : base(value)
    {
    }

    public static readonly StatusSaaSManagerWorkflowsApi InProgress = new("InProgress");

    public static readonly StatusSaaSManagerWorkflowsApi Waiting = new("Waiting");

    public static readonly StatusSaaSManagerWorkflowsApi Failed = new("Failed");

    public static readonly StatusSaaSManagerWorkflowsApi Completed = new("Completed");

    public static readonly StatusSaaSManagerWorkflowsApi Terminated = new("Terminated");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onWaiting,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Waiting => onWaiting(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == Terminated => onTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onWaiting,
        Action onFailed,
        Action onCompleted,
        Action onTerminated,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Waiting) onWaiting();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == Terminated) onTerminated();
        else otherwise(Value);
    }
}
