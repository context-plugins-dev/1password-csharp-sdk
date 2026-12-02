using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

public record StepCompletedResult
{
    /// <summary>
    /// When the step completed (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dtm")]
    public DateTimeOffset? Dtm { get; init; }

    /// <summary>
    /// The IDs of the steps that run next.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextStepIds")]
    public IReadOnlyList<string>? NextStepIds { get; init; }

    /// <summary>
    /// The run context after the step completed, if the step changed it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newContext")]
    public FlowItemScope? NewContext { get; init; }
}
