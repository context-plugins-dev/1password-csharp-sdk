using System;
using System.Text.Json.Serialization;
using Password1.Core.Models;

namespace Password1.Models;

/// <summary>
/// A reference to a vault.
/// </summary>
public record VaultRef
{
    /// <summary>
    /// The unique identifier of the referenced vault.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
