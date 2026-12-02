using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

public record DeviceCustomFieldPage
{
    /// <summary>
    /// The URL of the next page of results. Absent when there are no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next")]
    public string? Next { get; init; }

    /// <summary>
    /// The page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<DeviceField>? Results { get; init; }
}
