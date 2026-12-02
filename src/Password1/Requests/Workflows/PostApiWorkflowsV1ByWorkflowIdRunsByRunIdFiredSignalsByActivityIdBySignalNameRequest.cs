namespace Password1.Requests.Workflows;

/// <summary>
/// The inputs of the PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalName operation.
/// </summary>
public sealed record PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest
{
    /// <summary>
    /// The workflow's ID.
    /// </summary>
    public required string WorkflowId { get; init; }

    /// <summary>
    /// The run's ID.
    /// </summary>
    public required string RunId { get; init; }

    /// <summary>
    /// The ID of the waiting step the signal is fired on.
    /// </summary>
    public required string ActivityId { get; init; }

    /// <summary>
    /// The name of the signal to fire (one of the step's waiting actions).
    /// </summary>
    public required string SignalName { get; init; }

    /// <summary>
    /// Optional iteration ID, for a step inside a loop.
    /// </summary>
    public string? IterationId { get; init; }
}
