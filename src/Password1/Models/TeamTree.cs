using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// A team and its child teams, nested as a tree
/// </summary>
public record TeamTree
{
    /// <summary>
    /// The team's immediate child teams
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("children")]
    public IReadOnlyList<TeamTree>? Children { get; init; }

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
