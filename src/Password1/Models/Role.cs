using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// A role
/// </summary>
public record Role
{
    /// <summary>
    /// The role name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Users who possess this role
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("members")]
    public IReadOnlyList<RoleMember>? Members { get; init; }
}
