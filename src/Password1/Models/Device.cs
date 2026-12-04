using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// An asset (device)
/// </summary>
public record Device
{
    /// <summary>
    /// The asset's SaaS Manager ID. Supply to replace an existing asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The asset's external ID, sourced from the integration that imported it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The device's status. This is the status's reference ID; custom statuses are prefixed <c>user_</c>. Defaults to New on creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The base status the device's status maps to. Custom statuses always map to one of these.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusType")]
    public StatusType? StatusType { get; init; }

    /// <summary>
    /// The hardware vendor (manufacturer). Required when creating an asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hardwareVendor")]
    public string? HardwareVendor { get; init; }

    /// <summary>
    /// The model name. Required when creating an asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelName")]
    public string? ModelName { get; init; }

    /// <summary>
    /// The asset type, e.g. Laptop
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetType")]
    public string? AssetType { get; init; }

    /// <summary>
    /// The serial number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serialNumber")]
    public string? SerialNumber { get; init; }

    /// <summary>
    /// A description of the asset, sourced from integrations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The device name, sourced from integrations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceName")]
    public string? DeviceName { get; init; }

    /// <summary>
    /// The asset tag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetTag")]
    public string? AssetTag { get; init; }

    /// <summary>
    /// (ISO format) The purchase date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("purchasedDate")]
    public DateTimeOffset? PurchasedDate { get; init; }

    /// <summary>
    /// (ISO format) The disposal date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disposalDate")]
    public DateTimeOffset? DisposalDate { get; init; }

    /// <summary>
    /// (ISO format) The warranty expiration date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warrantyExpirationDate")]
    public DateTimeOffset? WarrantyExpirationDate { get; init; }

    /// <summary>
    /// (ISO format) The end of the asset's useful life
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifespanExpirationDate")]
    public DateTimeOffset? LifespanExpirationDate { get; init; }

    /// <summary>
    /// Notes about the asset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// The person the asset is assigned to. To set the assignee, use assignedToEmail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignedTo")]
    public DeviceAssignee? AssignedTo { get; init; }

    /// <summary>
    /// Assign the asset to a person by email address. Pass null to unassign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignedToEmail")]
    public string? AssignedToEmail { get; init; }

    /// <summary>
    /// The net price, in the currency given by netPriceCurrency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("netPrice")]
    public double? NetPrice { get; init; }

    /// <summary>
    /// The ISO currency code for netPrice. Defaults to your base currency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("netPriceCurrency")]
    public string? NetPriceCurrency { get; init; }

    /// <summary>
    /// (ISO format) The date the asset was enrolled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enrolledDtm")]
    public DateTimeOffset? EnrolledDtm { get; init; }

    /// <summary>
    /// The timestamp of the asset's last sync from an integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSyncDtm")]
    public DateTimeOffset? LastSyncDtm { get; init; }

    /// <summary>
    /// The asset's operating system platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public DevicePlatform? Platform { get; init; }

    /// <summary>
    /// The operating system version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("osVersion")]
    public string? OsVersion { get; init; }

    /// <summary>
    /// Whether the asset's storage is encrypted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isEncrypted")]
    public bool? IsEncrypted { get; init; }

    /// <summary>
    /// Custom field values, keyed by the field's lookup key. Each value is the field's value directly: a string (text/single-select), a number, an ISO-8601 date, an array of strings (multi-select), or a link object ({ href, description }).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, JsonElement>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The user that created the asset record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserInfo? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp for when the asset record was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDtm")]
    public DateTimeOffset? CreatedDtm { get; init; }

    /// <summary>
    /// The user that last modified the asset record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedBy")]
    public UserInfo? LastModifiedBy { get; init; }

    /// <summary>
    /// The timestamp for when the asset record was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }

    /// <summary>
    /// The asset's location. To set the location, use locationName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public DeviceLocation? Location { get; init; }

    /// <summary>
    /// Assign the asset to a location by name (a location is found or created). Pass null to clear.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationName")]
    public string? LocationName { get; init; }

    public virtual bool Equals(Device? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ExternalId.ValueEquals(other.ExternalId)
            && Status.ValueEquals(other.Status)
            && StatusType.ValueEquals(other.StatusType)
            && HardwareVendor.ValueEquals(other.HardwareVendor)
            && ModelName.ValueEquals(other.ModelName)
            && AssetType.ValueEquals(other.AssetType)
            && SerialNumber.ValueEquals(other.SerialNumber)
            && Description.ValueEquals(other.Description)
            && DeviceName.ValueEquals(other.DeviceName)
            && AssetTag.ValueEquals(other.AssetTag)
            && PurchasedDate.ValueEquals(other.PurchasedDate)
            && DisposalDate.ValueEquals(other.DisposalDate)
            && WarrantyExpirationDate.ValueEquals(other.WarrantyExpirationDate)
            && LifespanExpirationDate.ValueEquals(other.LifespanExpirationDate)
            && Notes.ValueEquals(other.Notes)
            && AssignedTo.ValueEquals(other.AssignedTo)
            && AssignedToEmail.ValueEquals(other.AssignedToEmail)
            && NetPrice.ValueEquals(other.NetPrice)
            && NetPriceCurrency.ValueEquals(other.NetPriceCurrency)
            && EnrolledDtm.ValueEquals(other.EnrolledDtm)
            && LastSyncDtm.ValueEquals(other.LastSyncDtm)
            && Platform.ValueEquals(other.Platform)
            && OsVersion.ValueEquals(other.OsVersion)
            && IsEncrypted.ValueEquals(other.IsEncrypted)
            && CustomFields.ValueEquals(other.CustomFields)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedDtm.ValueEquals(other.CreatedDtm)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastModifiedDtm.ValueEquals(other.LastModifiedDtm)
            && Location.ValueEquals(other.Location)
            && LocationName.ValueEquals(other.LocationName);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ExternalId);
        hash.AddValue(Status);
        hash.AddValue(StatusType);
        hash.AddValue(HardwareVendor);
        hash.AddValue(ModelName);
        hash.AddValue(AssetType);
        hash.AddValue(SerialNumber);
        hash.AddValue(Description);
        hash.AddValue(DeviceName);
        hash.AddValue(AssetTag);
        hash.AddValue(PurchasedDate);
        hash.AddValue(DisposalDate);
        hash.AddValue(WarrantyExpirationDate);
        hash.AddValue(LifespanExpirationDate);
        hash.AddValue(Notes);
        hash.AddValue(AssignedTo);
        hash.AddValue(AssignedToEmail);
        hash.AddValue(NetPrice);
        hash.AddValue(NetPriceCurrency);
        hash.AddValue(EnrolledDtm);
        hash.AddValue(LastSyncDtm);
        hash.AddValue(Platform);
        hash.AddValue(OsVersion);
        hash.AddValue(IsEncrypted);
        hash.AddValue(CustomFields);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedDtm);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastModifiedDtm);
        hash.AddValue(Location);
        hash.AddValue(LocationName);

        return hash.ToHashCode();
    }
}
