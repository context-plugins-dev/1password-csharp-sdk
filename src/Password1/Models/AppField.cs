using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// An application custom field definition
/// </summary>
public record AppField
{
    /// <summary>
    /// The custom field's unique ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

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
    public CustomerAppFieldType? Type { get; init; }

    /// <summary>
    /// For option-type fields, the available options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public IReadOnlyList<AppFieldOption>? Options { get; init; }

    /// <summary>
    /// Whether the field is shown in the App Hub
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showInAppHub")]
    public bool? ShowInAppHub { get; init; }

    /// <summary>
    /// Whether the field is available in reporting
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("showInReporting")]
    public bool? ShowInReporting { get; init; }

    public virtual bool Equals(AppField? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && LookupKey.ValueEquals(other.LookupKey)
            && Type.ValueEquals(other.Type)
            && Options.ValueEquals(other.Options)
            && ShowInAppHub.ValueEquals(other.ShowInAppHub)
            && ShowInReporting.ValueEquals(other.ShowInReporting);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(LookupKey);
        hash.AddValue(Type);
        hash.AddValue(Options);
        hash.AddValue(ShowInAppHub);
        hash.AddValue(ShowInReporting);

        return hash.ToHashCode();
    }
}
