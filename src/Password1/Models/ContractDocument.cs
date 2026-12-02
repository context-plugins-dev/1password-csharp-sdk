using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// A document linked to a contract
/// </summary>
public record ContractDocument
{
    /// <summary>
    /// A URL linking to the document
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkUrl")]
    public string? LinkUrl { get; init; }

    /// <summary>
    /// A description of the document
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }
}
