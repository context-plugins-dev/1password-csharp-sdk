using System;
using System.Text.Json.Serialization;
using Password1.Core.Models;

namespace Password1.Models;

public record Item
{
    /// <summary>
    /// The unique identifier of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
