using System.Text.Json.Serialization;
using Password1.Core.Models;
using Password1.Models.Enums;

namespace Password1.Models;

public record JsonPatch
{
    /// <summary>
    /// The operation to perform.
    /// </summary>
    [JsonPropertyName("op")]
    public required Op Op { get; init; }

    /// <summary>
    /// A JSON Pointer to the target location in the item.
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>
    /// The value to use in the operation. Required for add and replace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public object? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
