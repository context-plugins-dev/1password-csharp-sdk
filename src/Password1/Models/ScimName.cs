using System.Text.Json.Serialization;

namespace Password1.Models;

public record ScimName
{
    /// <summary>
    /// The full name formatted for display, e.g. "Ms. Barbara Jane Jensen, III".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formatted")]
    public string? Formatted { get; init; }

    /// <summary>
    /// The family (last) name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("familyName")]
    public string? FamilyName { get; init; }

    /// <summary>
    /// The given (first) name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("givenName")]
    public string? GivenName { get; init; }

    /// <summary>
    /// The middle name(s) of the user. Combined with the given name when stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("middleName")]
    public string? MiddleName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("honorificPrefix")]
    public string? HonorificPrefix { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("honorificSuffix")]
    public string? HonorificSuffix { get; init; }
}
