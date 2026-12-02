using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// A hierarchical tag with its children
/// </summary>
public record HierarchicalTag
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("children")]
    public IReadOnlyList<HierarchicalTag>? Children { get; init; }

    /// <summary>
    /// The tag id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The tag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// International version of the tag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nameIntl")]
    public IReadOnlyDictionary<string, string>? NameIntl { get; init; }
}
