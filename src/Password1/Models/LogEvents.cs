using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

public record LogEvents
{
    /// <summary>
    /// A cursor URL for the next page of results. Unlike the rest of the SaaS Manager API (which returns no value once paging is complete), the audit log is an append-only stream: this URL always points at where to resume, so keep following it to receive new events as they are written. The same URL is also returned in the <c>link</c> response header with <c>rel="next"</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next")]
    public string? Next { get; init; }

    /// <summary>
    /// The audit log events for this page, oldest first (or newest first when sortOrder is DESCENDING).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<LogEvent>? Results { get; init; }
}
