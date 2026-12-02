using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// A team together with its parent team ID
/// </summary>
public record TeamListItem
{
    /// <summary>
    /// The ID of the parent team, or null for a root team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentId")]
    public string? ParentId { get; init; }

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
