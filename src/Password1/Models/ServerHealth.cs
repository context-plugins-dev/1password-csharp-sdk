using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Models;

namespace Password1.Models;

/// <summary>
/// Represents the health status of the Connect server and its dependencies.
/// </summary>
public record ServerHealth
{
    /// <summary>
    /// The name of the Connect server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The version of the Connect server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// The health status of server dependencies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dependencies")]
    public IReadOnlyList<Dependency>? Dependencies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
