using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// A contract
/// </summary>
public record Contract
{
    /// <summary>
    /// The contract's SaaS Manager ID. Supply to update an existing contract.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Your own external ID for the contract. Supply to match an existing contract on update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// A reference for the contract, e.g. a PO number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ref")]
    public string? Ref { get; init; }

    /// <summary>
    /// The contract type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public ContractType? Type { get; init; }

    /// <summary>
    /// The vendor name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vendorName")]
    public string? VendorName { get; init; }

    /// <summary>
    /// (ISO format) The contract's start date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// (ISO format) The agreement date. Defaults to now on creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agreementDate")]
    public DateTimeOffset? AgreementDate { get; init; }

    /// <summary>
    /// (ISO format) The renewal date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("renewalDate")]
    public DateTimeOffset? RenewalDate { get; init; }

    /// <summary>
    /// Whether the contract is a rolling contract
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRolling")]
    public bool? IsRolling { get; init; }

    /// <summary>
    /// The number of days' notice required to terminate the contract
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminationNoticeDays")]
    public int? TerminationNoticeDays { get; init; }

    /// <summary>
    /// Whether the contract renews automatically
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAutomaticRenewal")]
    public bool? IsAutomaticRenewal { get; init; }

    /// <summary>
    /// Notes about the contract
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// The payment method
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentMethod")]
    public AppLicensePaymentMethod? PaymentMethod { get; init; }

    /// <summary>
    /// The email address of the contract's business owner
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessOwnerEmail")]
    public string? BusinessOwnerEmail { get; init; }

    /// <summary>
    /// The contract's line items
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public IReadOnlyList<ContractLineItem>? LineItems { get; init; }

    /// <summary>
    /// Documents linked to the contract
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documents")]
    public IReadOnlyList<ContractDocument>? Documents { get; init; }

    /// <summary>
    /// The user that created the contract record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public UserInfo? CreatedBy { get; init; }

    /// <summary>
    /// The timestamp for when the contract record was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDtm")]
    public DateTimeOffset? CreatedDtm { get; init; }

    /// <summary>
    /// The user that last modified the contract record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedBy")]
    public UserInfo? LastModifiedBy { get; init; }

    /// <summary>
    /// The timestamp for when the contract record was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }
}
