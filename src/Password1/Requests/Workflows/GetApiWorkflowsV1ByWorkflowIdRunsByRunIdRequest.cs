namespace Password1.Requests.Workflows;

/// <summary>
/// The inputs of the GetApiWorkflowsV1ByWorkflowIdRunsByRunId operation.
/// </summary>
public sealed record GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest
{
    public required string WorkflowId { get; init; }

    public required string RunId { get; init; }

    /// <summary>
    /// A comma-separated list of workflow variable IDs whose values should be included in each run's context. Values are omitted unless requested here. Reading a secret (password) variable additionally requires the <c>Workflows.Runs.ReadSecrets</c> scope.
    /// </summary>
    public string? Variables { get; init; }
}
