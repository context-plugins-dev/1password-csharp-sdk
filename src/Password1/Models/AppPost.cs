using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// The details used to create an application
/// </summary>
public record AppPost
{
    /// <summary>
    /// The ID of the application in the global application catalog. Provide this or globalAppName (exactly one).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalAppId")]
    public string? GlobalAppId { get; init; }

    /// <summary>
    /// The name of the application in the global application catalog. Provide this or globalAppId (exactly one).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalAppName")]
    public string? GlobalAppName { get; init; }

    /// <summary>
    /// Not used; supply vendorName instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vendorId")]
    public string? VendorId { get; init; }

    /// <summary>
    /// The vendor name. Required when globalAppName does not match a global application; a local vendor is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vendorName")]
    public string? VendorName { get; init; }

    /// <summary>
    /// The instance name, used to distinguish multiple instances of the same application
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    /// <summary>
    /// The application's status. Defaults to New.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAppPost? Status { get; init; }

    /// <summary>
    /// The application's owner roles and their members. Members are matched by ID, email or name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<Role>? Roles { get; init; }

    /// <summary>
    /// Custom field values, keyed by the field's lookup key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, JsonElement>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(AppPost? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalAppId.ValueEquals(other.GlobalAppId)
            && GlobalAppName.ValueEquals(other.GlobalAppName)
            && VendorId.ValueEquals(other.VendorId)
            && VendorName.ValueEquals(other.VendorName)
            && InstanceName.ValueEquals(other.InstanceName)
            && Status.ValueEquals(other.Status)
            && Roles.ValueEquals(other.Roles)
            && CustomFields.ValueEquals(other.CustomFields);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalAppId);
        hash.AddValue(GlobalAppName);
        hash.AddValue(VendorId);
        hash.AddValue(VendorName);
        hash.AddValue(InstanceName);
        hash.AddValue(Status);
        hash.AddValue(Roles);
        hash.AddValue(CustomFields);

        return hash.ToHashCode();
    }
}
