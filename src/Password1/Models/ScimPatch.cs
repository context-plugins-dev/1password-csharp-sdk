using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

public record ScimPatch
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemas")]
    public IReadOnlyList<string>? Schemas { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operations")]
    public IReadOnlyList<ScimPatchOp>? Operations { get; init; }

    /// <summary>
    /// The service-provider-assigned SCIM resource ID. Server-controlled; ignored on requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// An identifier for the resource as defined by the provisioning client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// Resource metadata (created/last-modified timestamps, resource type, location). Server-controlled; ignored on requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public ScimResourceTypeMetadata? Meta { get; init; }
}
