using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// Selected application fields to update. Omitted fields are left unchanged; fields set to null are cleared.
/// </summary>
public record AppPatch
{
    /// <summary>
    /// The application's unique ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The application name (read-only; derived from the underlying global application)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The instance name, used to distinguish multiple instances of the same application
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    /// <summary>
    /// The application's status, e.g. New, InReview, Managed, Accepted, Ignored, PlanToClose, Closed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAppPatch? Status { get; init; }

    /// <summary>
    /// Replace the application's owner roles. Members are matched by ID, email or name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<Role>? Roles { get; init; }

    /// <summary>
    /// Optional OAuth access risk level: Low, Medium or High
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("riskLevel")]
    public string? RiskLevel { get; init; }

    /// <summary>
    /// The application's vendor
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vendor")]
    public CompactVendor? Vendor { get; init; }

    /// <summary>
    /// The application's license plans
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licenses")]
    public IReadOnlyList<License>? Licenses { get; init; }

    /// <summary>
    /// Custom field values to set, keyed by the field's lookup key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, JsonElement>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The user that created the application record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserInfo? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp for when the application record was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDtm")]
    public DateTimeOffset? CreatedDtm { get; init; }

    /// <summary>
    /// The user that last modified the application record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedBy")]
    public UserInfo? LastModifiedBy { get; init; }

    /// <summary>
    /// The timestamp for when the application record was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }

    public virtual bool Equals(AppPatch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && InstanceName.ValueEquals(other.InstanceName)
            && Status.ValueEquals(other.Status)
            && Roles.ValueEquals(other.Roles)
            && RiskLevel.ValueEquals(other.RiskLevel)
            && Vendor.ValueEquals(other.Vendor)
            && Licenses.ValueEquals(other.Licenses)
            && CustomFields.ValueEquals(other.CustomFields)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedDtm.ValueEquals(other.CreatedDtm)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastModifiedDtm.ValueEquals(other.LastModifiedDtm);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(InstanceName);
        hash.AddValue(Status);
        hash.AddValue(Roles);
        hash.AddValue(RiskLevel);
        hash.AddValue(Vendor);
        hash.AddValue(Licenses);
        hash.AddValue(CustomFields);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedDtm);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastModifiedDtm);

        return hash.ToHashCode();
    }
}
