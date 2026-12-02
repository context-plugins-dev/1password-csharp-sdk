using System.Text.Json.Serialization;

namespace Password1.Models;

public record StepWaitingAction
{
    /// <summary>
    /// The signal's name, e.g. "Approve" or "Reject".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The URL to POST to in order to fire this signal and continue the run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("href")]
    public string? Href { get; init; }
}
