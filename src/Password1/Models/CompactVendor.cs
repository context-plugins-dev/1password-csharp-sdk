using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// An app vendor
/// </summary>
public record CompactVendor
{
    /// <summary>
    /// The vendor's id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The vendor's name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
