using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// A team that a person can belong to
/// </summary>
public record Team
{
    /// <summary>
    /// The team's unique ID. Omit when creating a team by name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The team's name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
