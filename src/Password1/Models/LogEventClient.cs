using System.Text.Json.Serialization;

namespace Password1.Models;

public record LogEventClient
{
    /// <summary>
    /// The IP address from which the event originated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipAddress")]
    public string? IpAddress { get; init; }
}
