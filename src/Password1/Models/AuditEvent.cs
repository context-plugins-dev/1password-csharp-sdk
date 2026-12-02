using System;
using System.Text.Json.Serialization;
using Password1.Core.Models;

namespace Password1.Models;

/// <summary>
/// Represents an audit event recording an action performed by a team member within the 1Password account.
/// </summary>
public record AuditEvent
{
    /// <summary>
    /// The unique identifier for the audit event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public Guid? Uuid { get; init; }

    /// <summary>
    /// When the action was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The UUID of the user who performed the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actor_uuid")]
    public Guid? ActorUuid { get; init; }

    /// <summary>
    /// Represents a user involved in an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actor_details")]
    public EventUser? ActorDetails { get; init; }

    /// <summary>
    /// The type of action that was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public string? Action { get; init; }

    /// <summary>
    /// The type of object the action was performed on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object_type")]
    public string? ObjectType { get; init; }

    /// <summary>
    /// The UUID of the object the action was performed on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object_uuid")]
    public Guid? ObjectUuid { get; init; }

    /// <summary>
    /// Additional details about the object of the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object_details")]
    public object? ObjectDetails { get; init; }

    /// <summary>
    /// An auxiliary identifier providing additional context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aux_id")]
    public int? AuxId { get; init; }

    /// <summary>
    /// An auxiliary UUID providing additional context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aux_uuid")]
    public Guid? AuxUuid { get; init; }

    /// <summary>
    /// Additional auxiliary details about the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aux_details")]
    public object? AuxDetails { get; init; }

    /// <summary>
    /// Additional auxiliary information about the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aux_info")]
    public string? AuxInfo { get; init; }

    /// <summary>
    /// Information about the session in which the action occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("session")]
    public Session? Session { get; init; }

    /// <summary>
    /// Geographic location information associated with an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public EventLocation? Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
