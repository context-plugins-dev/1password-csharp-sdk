using System.Text.Json.Serialization;
using Password1.Core.Models;

namespace Password1.Models;

/// <summary>
/// Represents an error response from the Events API.
/// </summary>
public record ErrorError1PasswordEventsAuditEventsApi
{
    /// <summary>
    /// The HTTP status code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public int? Status { get; init; }

    /// <summary>
    /// A human-readable error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
