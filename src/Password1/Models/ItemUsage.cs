using System;
using System.Text.Json.Serialization;
using Password1.Core.Models;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// Represents a record of an item in a shared vault being accessed, modified, or used.
/// </summary>
public record ItemUsage
{
    /// <summary>
    /// The unique identifier for the item usage record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uuid")]
    public Guid? Uuid { get; init; }

    /// <summary>
    /// When the item was accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The version of the item that was used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("used_version")]
    public int? UsedVersion { get; init; }

    /// <summary>
    /// The UUID of the vault containing the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vault_uuid")]
    public Guid? VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the item that was used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("item_uuid")]
    public Guid? ItemUuid { get; init; }

    /// <summary>
    /// The type of action performed on the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public Action1PasswordEventsItemUsagesApi? Action { get; init; }

    /// <summary>
    /// Represents a user involved in an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public EventUser? User { get; init; }

    /// <summary>
    /// Information about the client application used in an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client")]
    public EventClient? Client { get; init; }

    /// <summary>
    /// Geographic location information associated with an event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public EventLocation? Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
