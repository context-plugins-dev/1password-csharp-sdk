using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// An asset custom field definition
/// </summary>
public record DeviceField
{
    /// <summary>
    /// The custom field's unique ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The ID of the integration that provides the field, if any
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerId")]
    public string? ProviderId { get; init; }

    /// <summary>
    /// The custom field's display name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The lookup key used as the field's key in the customFields object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookupKey")]
    public string? LookupKey { get; init; }

    /// <summary>
    /// The custom field's value type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public DeviceCustomFieldType? Type { get; init; }

    /// <summary>
    /// For option-type fields, the available options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<DeviceFieldOption>? Options { get; init; }

    public virtual bool Equals(DeviceField? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ProviderId.ValueEquals(other.ProviderId)
            && Name.ValueEquals(other.Name)
            && LookupKey.ValueEquals(other.LookupKey)
            && Type.ValueEquals(other.Type)
            && Options.ValueEquals(other.Options);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ProviderId);
        hash.AddValue(Name);
        hash.AddValue(LookupKey);
        hash.AddValue(Type);
        hash.AddValue(Options);

        return hash.ToHashCode();
    }
}
