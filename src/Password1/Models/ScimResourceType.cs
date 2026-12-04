using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record ScimResourceType
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemas")]
    public IReadOnlyList<string>? Schemas { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpoint")]
    public string? Endpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public string? Schema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaExtensions")]
    public string? SchemaExtensions { get; init; }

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

    public virtual bool Equals(ScimResourceType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schemas.ValueEquals(other.Schemas)
            && Name.ValueEquals(other.Name)
            && Endpoint.ValueEquals(other.Endpoint)
            && Description.ValueEquals(other.Description)
            && Schema.ValueEquals(other.Schema)
            && SchemaExtensions.ValueEquals(other.SchemaExtensions)
            && Id.ValueEquals(other.Id)
            && ExternalId.ValueEquals(other.ExternalId)
            && Meta.ValueEquals(other.Meta);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schemas);
        hash.AddValue(Name);
        hash.AddValue(Endpoint);
        hash.AddValue(Description);
        hash.AddValue(Schema);
        hash.AddValue(SchemaExtensions);
        hash.AddValue(Id);
        hash.AddValue(ExternalId);
        hash.AddValue(Meta);

        return hash.ToHashCode();
    }
}
