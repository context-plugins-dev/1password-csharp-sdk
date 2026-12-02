using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

public record StepWaitingResult
{
    /// <summary>
    /// When the step started waiting (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dtm")]
    public DateTimeOffset? Dtm { get; init; }

    /// <summary>
    /// If the step is waiting on a timer, when it will resume (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("until")]
    public DateTimeOffset? Until { get; init; }

    /// <summary>
    /// The signals that can be fired on this step to make the run continue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<StepWaitingAction>? Actions { get; init; }
}
