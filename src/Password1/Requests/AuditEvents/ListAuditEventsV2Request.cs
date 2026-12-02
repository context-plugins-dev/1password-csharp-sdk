using Password1.Models;

namespace Password1.Requests.AuditEvents;

/// <summary>
/// The inputs of the ListAuditEventsV2 operation.
/// </summary>
public sealed record ListAuditEventsV2Request
{
    public required EventRequest Body { get; init; }
}
