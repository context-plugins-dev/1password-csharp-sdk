using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// Selected device fields to update. Omitted fields are left unchanged; fields set to null are cleared.
/// </summary>
public record DevicePatch
{
    /// <summary>
    /// The device's status, e.g. Deployed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// A description of the device
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Assign the device to a person by email address. Pass null to unassign.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignedToEmail")]
    public string? AssignedToEmail { get; init; }

    /// <summary>
    /// Assign the device to a location by name (a location is found or created). Pass null to clear.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locationName")]
    public string? LocationName { get; init; }

    /// <summary>
    /// The serial number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serialNumber")]
    public string? SerialNumber { get; init; }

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
    [JsonPropertyName("purchaseDate")]
    public DateTimeOffset? PurchaseDate { get; init; }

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
    /// (ISO format) The end of the device's useful life
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifespanExpirationDate")]
    public DateTimeOffset? LifespanExpirationDate { get; init; }

    /// <summary>
    /// (ISO format) The date the device was enrolled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enrolledDtm")]
    public DateTimeOffset? EnrolledDtm { get; init; }

    /// <summary>
    /// The net price, in the currency given by netPriceCurrency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("netPrice")]
    public double? NetPrice { get; init; }

    /// <summary>
    /// The ISO currency code for netPrice
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("netPriceCurrency")]
    public string? NetPriceCurrency { get; init; }

    /// <summary>
    /// Notes about the device
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// Whether the device's storage is encrypted
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isEncrypted")]
    public bool? IsEncrypted { get; init; }

    /// <summary>
    /// The device's operating system platform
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
    /// The device name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceName")]
    public string? DeviceName { get; init; }

    /// <summary>
    /// The device's SaaS Manager ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The device's external ID, sourced from the integration that imported it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The hardware vendor (manufacturer)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hardwareVendor")]
    public string? HardwareVendor { get; init; }

    /// <summary>
    /// The model name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelName")]
    public string? ModelName { get; init; }

    /// <summary>
    /// The asset type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetType")]
    public string? AssetType { get; init; }

    /// <summary>
    /// The timestamp of the device's last sync from an integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSyncDtm")]
    public DateTimeOffset? LastSyncDtm { get; init; }

    /// <summary>
    /// The user that created the device record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserInfo? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp for when the device record was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDtm")]
    public DateTimeOffset? CreatedDtm { get; init; }

    /// <summary>
    /// The user that last modified the device record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedBy")]
    public UserInfo? LastModifiedBy { get; init; }

    /// <summary>
    /// The timestamp for when the device record was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }

    /// <summary>
    /// The device's location. To set the location, use locationName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public DeviceLocation? Location { get; init; }

    public virtual bool Equals(DevicePatch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && AssignedToEmail.ValueEquals(other.AssignedToEmail)
            && LocationName.ValueEquals(other.LocationName)
            && SerialNumber.ValueEquals(other.SerialNumber)
            && AssetTag.ValueEquals(other.AssetTag)
            && PurchaseDate.ValueEquals(other.PurchaseDate)
            && DisposalDate.ValueEquals(other.DisposalDate)
            && WarrantyExpirationDate.ValueEquals(other.WarrantyExpirationDate)
            && LifespanExpirationDate.ValueEquals(other.LifespanExpirationDate)
            && EnrolledDtm.ValueEquals(other.EnrolledDtm)
            && NetPrice.ValueEquals(other.NetPrice)
            && NetPriceCurrency.ValueEquals(other.NetPriceCurrency)
            && Notes.ValueEquals(other.Notes)
            && IsEncrypted.ValueEquals(other.IsEncrypted)
            && Platform.ValueEquals(other.Platform)
            && OsVersion.ValueEquals(other.OsVersion)
            && CustomFields.ValueEquals(other.CustomFields)
            && DeviceName.ValueEquals(other.DeviceName)
            && Id.ValueEquals(other.Id)
            && ExternalId.ValueEquals(other.ExternalId)
            && HardwareVendor.ValueEquals(other.HardwareVendor)
            && ModelName.ValueEquals(other.ModelName)
            && AssetType.ValueEquals(other.AssetType)
            && LastSyncDtm.ValueEquals(other.LastSyncDtm)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedDtm.ValueEquals(other.CreatedDtm)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastModifiedDtm.ValueEquals(other.LastModifiedDtm)
            && Location.ValueEquals(other.Location);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(AssignedToEmail);
        hash.AddValue(LocationName);
        hash.AddValue(SerialNumber);
        hash.AddValue(AssetTag);
        hash.AddValue(PurchaseDate);
        hash.AddValue(DisposalDate);
        hash.AddValue(WarrantyExpirationDate);
        hash.AddValue(LifespanExpirationDate);
        hash.AddValue(EnrolledDtm);
        hash.AddValue(NetPrice);
        hash.AddValue(NetPriceCurrency);
        hash.AddValue(Notes);
        hash.AddValue(IsEncrypted);
        hash.AddValue(Platform);
        hash.AddValue(OsVersion);
        hash.AddValue(CustomFields);
        hash.AddValue(DeviceName);
        hash.AddValue(Id);
        hash.AddValue(ExternalId);
        hash.AddValue(HardwareVendor);
        hash.AddValue(ModelName);
        hash.AddValue(AssetType);
        hash.AddValue(LastSyncDtm);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedDtm);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastModifiedDtm);
        hash.AddValue(Location);

        return hash.ToHashCode();
    }
}
