using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// An application
/// </summary>
public record App
{
    /// <summary>
    /// The application's unique ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The application name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the application
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The instance name, used to distinguish multiple instances of the same application
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    /// <summary>
    /// The application's status in SaaS Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusSaaSManagerApplicationsApi? Status { get; init; }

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
    /// Custom field values, keyed by the field's lookup key. Each value is the field's value directly: a string (text/single-select), a number, an ISO-8601 date, or an array of strings (multi-select).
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
    /// Whether the application has been deleted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; init; }

    /// <summary>
    /// The timestamp for when the application record was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }

    /// <summary>
    /// The application's owner roles and their members
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<Role>? Roles { get; init; }

    /// <summary>
    /// Whether the application is recognised in the global application catalog
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isGlobal")]
    public bool? IsGlobal { get; init; }

    /// <summary>
    /// The application's primary category
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mainCategory")]
    public Tag? MainCategory { get; init; }

    /// <summary>
    /// The application's additional categories
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherCategories")]
    public IReadOnlyList<Tag>? OtherCategories { get; init; }

    /// <summary>
    /// The application's domains
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domains")]
    public IReadOnlyList<string>? Domains { get; init; }

    /// <summary>
    /// A URL for the application's logo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logoUrl")]
    public string? LogoUrl { get; init; }

    /// <summary>
    /// The application's single sign-on URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signOnUrl")]
    public string? SignOnUrl { get; init; }

    /// <summary>
    /// Links to pages containing application details
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public AppLinks? Links { get; init; }

    public virtual bool Equals(App? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && InstanceName.ValueEquals(other.InstanceName)
            && Status.ValueEquals(other.Status)
            && RiskLevel.ValueEquals(other.RiskLevel)
            && Vendor.ValueEquals(other.Vendor)
            && Licenses.ValueEquals(other.Licenses)
            && CustomFields.ValueEquals(other.CustomFields)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedDtm.ValueEquals(other.CreatedDtm)
            && Deleted.ValueEquals(other.Deleted)
            && LastModifiedDtm.ValueEquals(other.LastModifiedDtm)
            && Roles.ValueEquals(other.Roles)
            && IsGlobal.ValueEquals(other.IsGlobal)
            && MainCategory.ValueEquals(other.MainCategory)
            && OtherCategories.ValueEquals(other.OtherCategories)
            && Domains.ValueEquals(other.Domains)
            && LogoUrl.ValueEquals(other.LogoUrl)
            && SignOnUrl.ValueEquals(other.SignOnUrl)
            && Links.ValueEquals(other.Links);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(InstanceName);
        hash.AddValue(Status);
        hash.AddValue(RiskLevel);
        hash.AddValue(Vendor);
        hash.AddValue(Licenses);
        hash.AddValue(CustomFields);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedDtm);
        hash.AddValue(Deleted);
        hash.AddValue(LastModifiedDtm);
        hash.AddValue(Roles);
        hash.AddValue(IsGlobal);
        hash.AddValue(MainCategory);
        hash.AddValue(OtherCategories);
        hash.AddValue(Domains);
        hash.AddValue(LogoUrl);
        hash.AddValue(SignOnUrl);
        hash.AddValue(Links);

        return hash.ToHashCode();
    }
}
