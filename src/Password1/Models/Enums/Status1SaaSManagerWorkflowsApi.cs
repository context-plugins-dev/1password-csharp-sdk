using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The step's status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status1SaaSManagerWorkflowsApi>))]
public sealed record Status1SaaSManagerWorkflowsApi : OpenStringEnum<Status1SaaSManagerWorkflowsApi>
{
    private Status1SaaSManagerWorkflowsApi(string value) : base(value)
    {
    }

    public static readonly Status1SaaSManagerWorkflowsApi NotStarted = new("NotStarted");

    public static readonly Status1SaaSManagerWorkflowsApi InProgress = new("InProgress");

    public static readonly Status1SaaSManagerWorkflowsApi Waiting = new("Waiting");

    public static readonly Status1SaaSManagerWorkflowsApi Failed = new("Failed");

    public static readonly Status1SaaSManagerWorkflowsApi Completed = new("Completed");

    public static readonly Status1SaaSManagerWorkflowsApi Skipped = new("Skipped");

    public static readonly Status1SaaSManagerWorkflowsApi SkippedWithError = new("SkippedWithError");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onInProgress,
        Func<TResult> onWaiting,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onSkipped,
        Func<TResult> onSkippedWithError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Waiting => onWaiting(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == Skipped => onSkipped(),
            _ when this == SkippedWithError => onSkippedWithError(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onInProgress,
        Action onWaiting,
        Action onFailed,
        Action onCompleted,
        Action onSkipped,
        Action onSkippedWithError,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == InProgress) onInProgress();
        else if (this == Waiting) onWaiting();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == Skipped) onSkipped();
        else if (this == SkippedWithError) onSkippedWithError();
        else otherwise(Value);
    }
}
