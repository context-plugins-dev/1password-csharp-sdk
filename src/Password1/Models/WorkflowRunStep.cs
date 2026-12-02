using System.Text.Json.Serialization;
using Password1.Models.Enums;

namespace Password1.Models;

public record WorkflowRunStep
{
    /// <summary>
    /// The step's unique ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The step type, e.g. "SendEmail", "Wait", "SetAppStatus".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The step's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The step's status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status1SaaSManagerWorkflowsApi? Status { get; init; }

    /// <summary>
    /// Present when the step has completed; details of the result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completed")]
    public StepCompletedResult? Completed { get; init; }

    /// <summary>
    /// Present when the step is waiting; details of what it is waiting for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waiting")]
    public StepWaitingResult? Waiting { get; init; }

    /// <summary>
    /// Present when the step has failed; details of the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed")]
    public StepFailedResult? Failed { get; init; }
}
