using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Password1.Core.Models;

namespace Password1.Models;

public record Vault
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    [RegularExpression("^[\\da-z]{26}$")]
    public string? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
