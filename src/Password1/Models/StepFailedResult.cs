using System;
using System.Text.Json.Serialization;

namespace Password1.Models;

public record StepFailedResult
{
    /// <summary>
    /// When the step failed (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dtm")]
    public DateTimeOffset? Dtm { get; init; }

    /// <summary>
    /// The failure message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }
}
