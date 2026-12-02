using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// An option that an option-type custom field can take
/// </summary>
public record DeviceFieldOption
{
    /// <summary>
    /// The option's ID, used as its value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The option's display label
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }
}
