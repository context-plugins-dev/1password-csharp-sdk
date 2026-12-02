using System.Text.Json.Serialization;
using Password1.Core.Models;
using Password1.Core.Validation;
using Password1.Core.Validation.Attributes;

namespace Password1.Models;

/// <summary>
/// Represents a URL associated with an item.
/// </summary>
public record Url
{
    /// <summary>
    /// Whether this is the primary URL for the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primary")]
    public bool? Primary { get; init; }

    /// <summary>
    /// The URL value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("href")]
    [Format(FormatKind.Uri)]
    public string? Href { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
