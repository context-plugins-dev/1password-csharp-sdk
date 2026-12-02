namespace Password1.Requests.Workflows;

/// <summary>
/// The inputs of the GetApiWorkflowsV1ByWorkflowId operation.
/// </summary>
public sealed record GetApiWorkflowsV1ByWorkflowIdRequest
{
    public required string WorkflowId { get; init; }
}
