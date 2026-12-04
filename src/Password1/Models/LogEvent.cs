using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record LogEvent
{
    /// <summary>
    /// The SaaS Manager ID for the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public long? Id { get; init; }

    /// <summary>
    /// The date and time the event occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("published")]
    public DateTimeOffset? Published { get; init; }

    /// <summary>
    /// The event type, e.g. "employee_login_success". See the list of event types in the documentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventType")]
    public string? EventType { get; init; }

    /// <summary>
    /// The user who performed the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actor")]
    public LogEventActor? Actor { get; init; }

    /// <summary>
    /// The client the action originated from. Omitted for SaaS Manager system events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client")]
    public LogEventClient? Client { get; init; }

    /// <summary>
    /// The objects the action was performed on. Not all events have targets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public IReadOnlyList<LogEventTarget>? Target { get; init; }

    /// <summary>
    /// Detailed information about the event. The shape varies by event type, e.g. field-value changes or counts of objects updated by an integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public JsonElement? Details { get; init; }

    public virtual bool Equals(LogEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Published.ValueEquals(other.Published)
            && EventType.ValueEquals(other.EventType)
            && Actor.ValueEquals(other.Actor)
            && Client.ValueEquals(other.Client)
            && Target.ValueEquals(other.Target)
            && Details.ValueEquals(other.Details);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Published);
        hash.AddValue(EventType);
        hash.AddValue(Actor);
        hash.AddValue(Client);
        hash.AddValue(Target);
        hash.AddValue(Details);

        return hash.ToHashCode();
    }
}
